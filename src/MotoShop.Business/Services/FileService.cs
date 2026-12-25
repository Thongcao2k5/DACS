using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MotoShop.Business.DTOs;
using MotoShop.Business.Interfaces;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace MotoShop.Business.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly ILogger<FileService> _logger;
        private readonly string? _cloudName;
        private readonly string? _apiKey;
        private readonly string? _apiSecret;

        private readonly string[] _allowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };
        private readonly string[] _allowedMimeTypes = { "image/jpeg", "image/png", "image/webp" };

        private bool UseCloudinary =>
            !string.IsNullOrWhiteSpace(_cloudName) &&
            !string.IsNullOrWhiteSpace(_apiKey) &&
            !string.IsNullOrWhiteSpace(_apiSecret);

        public FileService(
            IWebHostEnvironment environment,
            IConfiguration configuration,
            IHttpClientFactory httpClientFactory,
            ILogger<FileService> logger)
        {
            _environment = environment;
            _httpClientFactory = httpClientFactory;
            _logger = logger;
            _cloudName = configuration["Cloudinary:CloudName"];
            _apiKey = configuration["Cloudinary:ApiKey"];
            _apiSecret = configuration["Cloudinary:ApiSecret"];
        }

        public async Task<FileUploadResult> SaveFileAsync(IFormFile file, string subFolder)
        {
            var validation = await ValidateAndReadImageAsync(file);
            if (!validation.IsValid)
                return FileUploadResult.Fail(validation.Error!);

            if (UseCloudinary)
            {
                var uploadedUrl = await UploadToCloudinaryAsync(
                    validation.Bytes!,
                    validation.Extension!,
                    validation.ContentType!,
                    subFolder);

                return uploadedUrl != null
                    ? FileUploadResult.Success(uploadedUrl)
                    : FileUploadResult.Fail("Không thể tải ảnh lên Cloudinary.");
            }

            return await SaveToLocalAsync(validation.Bytes!, validation.Extension!, subFolder);
        }

        public async Task<FileUploadResult> SaveProductImageAsync(IFormFile file, string subFolder)
        {
            var validation = await ValidateAndReadImageAsync(file);
            if (!validation.IsValid)
                return FileUploadResult.Fail(validation.Error!);

            byte[] outputBytes = validation.Bytes!;
            var extension = validation.Extension!;

            using (var ms = new MemoryStream(validation.Bytes!))
            using (var image = await Image.LoadAsync(ms))
            {
                if (image.Width > 800 || image.Height > 800)
                {
                    image.Mutate(x => x.Resize(new ResizeOptions
                    {
                        Size = new Size(800, 800),
                        Mode = ResizeMode.Max
                    }));

                    using var resizedStream = new MemoryStream();
                    switch (extension)
                    {
                        case ".png":
                            await image.SaveAsPngAsync(resizedStream);
                            break;
                        case ".webp":
                            await image.SaveAsWebpAsync(resizedStream);
                            break;
                        default:
                            await image.SaveAsJpegAsync(resizedStream);
                            break;
                    }
                    outputBytes = resizedStream.ToArray();
                }
            }

            if (UseCloudinary)
            {
                var uploadedUrl = await UploadToCloudinaryAsync(
                    outputBytes,
                    extension,
                    validation.ContentType!,
                    subFolder);

                if (uploadedUrl == null)
                    return FileUploadResult.Fail("Không thể tải ảnh sản phẩm lên Cloudinary.");

                return FileUploadResult.SuccessWithPaths(new Dictionary<string, string>
                {
                    { "Full", uploadedUrl }, { "Medium", uploadedUrl }, { "Thumb", uploadedUrl }
                });
            }

            var localResult = await SaveToLocalAsync(outputBytes, extension, subFolder);
            if (!localResult.IsSuccess || string.IsNullOrEmpty(localResult.FilePath))
                return FileUploadResult.Fail(localResult.ErrorMessage ?? "Lưu ảnh thất bại.");

            return FileUploadResult.SuccessWithPaths(new Dictionary<string, string>
            {
                { "Full", localResult.FilePath }, { "Medium", localResult.FilePath }, { "Thumb", localResult.FilePath }
            });
        }

        public void DeleteFile(string fileUrl)
        {
            if (string.IsNullOrWhiteSpace(fileUrl)) return;

            if (UseCloudinary &&
                fileUrl.StartsWith("https://res.cloudinary.com/", StringComparison.OrdinalIgnoreCase))
            {
                var publicId = ExtractCloudinaryPublicId(fileUrl);
                if (!string.IsNullOrWhiteSpace(publicId))
                {
                    _ = Task.Run(() => DeleteFromCloudinaryAsync(publicId));
                }
                return;
            }

            var wwwrootPath = _environment.WebRootPath;
            if (string.IsNullOrWhiteSpace(wwwrootPath)) return;

            var filePath = Path.Combine(wwwrootPath, fileUrl.TrimStart('/'));
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            if (fileUrl.Contains("-full"))
            {
                var thumbPath = Path.Combine(wwwrootPath, fileUrl.Replace("-full", "-thumb").TrimStart('/'));
                var mediumPath = Path.Combine(wwwrootPath, fileUrl.Replace("-full", "-medium").TrimStart('/'));
                if (File.Exists(thumbPath)) File.Delete(thumbPath);
                if (File.Exists(mediumPath)) File.Delete(mediumPath);
            }
        }

        private async Task<(bool IsValid, string? Error, byte[]? Bytes, string? Extension, string? ContentType)> ValidateAndReadImageAsync(IFormFile file)
        {
            if (file == null)
                return (false, "Không có file.", null, null, null);

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!_allowedExtensions.Contains(extension))
                return (false, "Định dạng file không được hỗ trợ. Chỉ chấp nhận JPG, PNG, WEBP.", null, null, null);

            var contentType = file.ContentType.ToLowerInvariant();
            if (!_allowedMimeTypes.Contains(contentType))
                return (false, "Loại MIME không hợp lệ.", null, null, null);

            if (file.Length > 5 * 1024 * 1024)
                return (false, "Kích thước file tối đa là 5MB.", null, null, null);

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            var bytes = ms.ToArray();

            if (!IsValidImage(bytes))
                return (false, "Nội dung file không phải ảnh hợp lệ.", null, null, null);

            return (true, null, bytes, extension, contentType);
        }

        private async Task<FileUploadResult> SaveToLocalAsync(byte[] bytes, string extension, string subFolder)
        {
            var wwwrootPath = _environment.WebRootPath;
            var folderPath = Path.Combine(wwwrootPath, "uploads", subFolder);
            if (!Directory.Exists(folderPath)) Directory.CreateDirectory(folderPath);

            var fileName = $"{Guid.NewGuid()}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);
            await File.WriteAllBytesAsync(fullPath, bytes);

            var relativePath = $"/uploads/{subFolder}/{fileName}".Replace("\\", "/");
            return FileUploadResult.Success(relativePath);
        }

        private async Task<string?> UploadToCloudinaryAsync(byte[] bytes, string extension, string contentType, string subFolder)
        {
            try
            {
                var safeSubFolder = Regex.Replace(subFolder ?? "misc", @"[^a-zA-Z0-9/_-]", "").Trim('/');
                var folder = string.IsNullOrEmpty(safeSubFolder) ? "motoshop" : $"motoshop/{safeSubFolder}";
                var publicId = Guid.NewGuid().ToString("N");
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();

                var signParams = new SortedDictionary<string, string>(StringComparer.Ordinal)
                {
                    ["folder"] = folder,
                    ["public_id"] = publicId,
                    ["timestamp"] = timestamp
                };
                var signature = ComputeCloudinarySignature(signParams, _apiSecret!);

                using var form = new MultipartFormDataContent();
                var fileContent = new ByteArrayContent(bytes);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse(contentType);
                form.Add(fileContent, "file", $"{publicId}{extension}");
                form.Add(new StringContent(_apiKey!), "api_key");
                form.Add(new StringContent(timestamp), "timestamp");
                form.Add(new StringContent(folder), "folder");
                form.Add(new StringContent(publicId), "public_id");
                form.Add(new StringContent(signature), "signature");

                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(30);
                var endpoint = $"https://api.cloudinary.com/v1_1/{_cloudName}/image/upload";
                using var response = await client.PostAsync(endpoint, form);
                var json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Cloudinary upload failed ({Status}): {Body}", (int)response.StatusCode, json);
                    return null;
                }

                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.TryGetProperty("secure_url", out var secureUrl))
                {
                    return secureUrl.GetString();
                }

                return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Cloudinary upload exception");
                return null;
            }
        }

        private async Task DeleteFromCloudinaryAsync(string publicId)
        {
            try
            {
                var timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                var signParams = new SortedDictionary<string, string>(StringComparer.Ordinal)
                {
                    ["public_id"] = publicId,
                    ["timestamp"] = timestamp
                };
                var signature = ComputeCloudinarySignature(signParams, _apiSecret!);

                using var form = new MultipartFormDataContent();
                form.Add(new StringContent(publicId), "public_id");
                form.Add(new StringContent(_apiKey!), "api_key");
                form.Add(new StringContent(timestamp), "timestamp");
                form.Add(new StringContent(signature), "signature");

                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(10);
                var endpoint = $"https://api.cloudinary.com/v1_1/{_cloudName}/image/destroy";
                using var response = await client.PostAsync(endpoint, form);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();
                    _logger.LogWarning("Cloudinary destroy failed ({Status}): {Body}", (int)response.StatusCode, body);
                }
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Cloudinary destroy exception for {PublicId}", publicId);
            }
        }

        private static string ComputeCloudinarySignature(SortedDictionary<string, string> parameters, string apiSecret)
        {
            var payload = string.Join("&", parameters.Select(kv => $"{kv.Key}={kv.Value}")) + apiSecret;
            var hash = SHA1.HashData(Encoding.UTF8.GetBytes(payload));
            return Convert.ToHexString(hash).ToLowerInvariant();
        }

        private static string? ExtractCloudinaryPublicId(string url)
        {
            const string marker = "/image/upload/";
            var idx = url.IndexOf(marker, StringComparison.OrdinalIgnoreCase);
            if (idx < 0) return null;

            var rest = url[(idx + marker.Length)..].Split('?')[0];
            var segments = rest.Split('/', StringSplitOptions.RemoveEmptyEntries);
            if (segments.Length == 0) return null;

            var start = 0;
            if (segments[0].Length > 1 && segments[0][0] == 'v' && segments[0][1..].All(char.IsDigit))
            {
                start = 1;
            }
            if (start >= segments.Length) return null;

            var pathWithExt = string.Join("/", segments[start..]);
            var dotIdx = pathWithExt.LastIndexOf('.');
            return dotIdx > 0 ? pathWithExt[..dotIdx] : pathWithExt;
        }

        private static bool IsValidImage(byte[] bytes)
        {
            if (bytes.Length < 4) return false;

            // JPEG: FF D8 FF
            if (bytes[0] == 0xFF && bytes[1] == 0xD8 && bytes[2] == 0xFF)
                return true;
            // PNG: 89 50 4E 47
            if (bytes[0] == 0x89 && bytes[1] == 0x50 && bytes[2] == 0x4E && bytes[3] == 0x47)
                return true;
            // WEBP: 52 49 46 46 (RIFF)
            if (bytes[0] == 0x52 && bytes[1] == 0x49 && bytes[2] == 0x46 && bytes[3] == 0x46)
                return true;

            return false;
        }
    }
}

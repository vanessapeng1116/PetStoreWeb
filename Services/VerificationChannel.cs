using System.Security.Cryptography;
using Microsoft.Extensions.Caching.Memory;

namespace PetStoreWeb.Services
{
    public enum VerificationChannel
    {
        Email,
        Phone
    }

    public interface IContactVerificationService
    {
        string GenerateAndSendCode(VerificationChannel channel, string destination);
        bool VerifyCode(VerificationChannel channel, string destination, string code);
    }

    public class ConsoleContactVerificationService : IContactVerificationService
    {
        private readonly IMemoryCache _cache;
        private readonly ILogger<ConsoleContactVerificationService> _logger;

        public ConsoleContactVerificationService(IMemoryCache cache, ILogger<ConsoleContactVerificationService> logger)
        {
            _cache = cache;
            _logger = logger;
        }

        private static string BuildCacheKey(VerificationChannel channel, string destination)
            => $"verify:{channel}:{destination.Trim().ToLowerInvariant()}";

        public string GenerateAndSendCode(VerificationChannel channel, string destination)
        {
            var code = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
            var key = BuildCacheKey(channel, destination);

            _cache.Set(key, code, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(10)
            });

            if (channel == VerificationChannel.Email)
            {
                _logger.LogWarning("【Email 驗證碼】收件信箱：{Destination}｜驗證碼：{Code}（10 分鐘內有效）", destination, code);
            }
            else
            {
                _logger.LogWarning("【手機簡訊驗證碼】手機號碼：{Destination}｜驗證碼：{Code}（10 分鐘內有效）", destination, code);
            }

            return code;
        }

        public bool VerifyCode(VerificationChannel channel, string destination, string code)
        {
            var key = BuildCacheKey(channel, destination);
            if (!_cache.TryGetValue<string>(key, out var expected) || string.IsNullOrWhiteSpace(expected))
            {
                return false;
            }

            var isMatch = string.Equals(expected, code.Trim(), StringComparison.Ordinal);
            if (isMatch)
            {
                _cache.Remove(key);
            }
            return isMatch;
        }
    }
}
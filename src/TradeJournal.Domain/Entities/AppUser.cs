using TradeJounal.Domain.Common;
using TradeJounal.Domain.Enums;

namespace TradeJounal.Domain.Entities
{
    public class AppUser : BaseEntity
    {
        public string Email { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public UserRole Role { get; private set; }
        public bool IsActive { get; private set; } = true;
        public decimal MaxRiskPercentPerTrade { get; private set; }
        public decimal AccountCapital {  get; private set; }
        public decimal MaxDailyLoss { get; private set; }

        private AppUser() { }

        public static AppUser Create(string email, string fullName, string passwordHash, UserRole role, decimal maxRiskPercentPerTrade, decimal accountCapital, decimal maxDailyLoss, bool isActive=true)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(email);
            ArgumentException.ThrowIfNullOrWhiteSpace(fullName);
            ArgumentException.ThrowIfNullOrWhiteSpace(passwordHash);
            

            var user = new AppUser()
            {
                Email = email.Trim().ToLowerInvariant(),
                FullName = fullName.Trim(),
                PasswordHash = passwordHash,
                Role = role,
                IsActive = isActive,
            };

            user.UpdateRiskSettings(maxRiskPercentPerTrade, accountCapital,maxDailyLoss);
            return user;
        }

        public void UpdateRiskSettings(decimal maxRiskPercentPerTrade, decimal accountCapital, decimal maxDailyLoss)
        {

            if (accountCapital <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accountCapital), "Account capital must be positive");
            }
            if (maxDailyLoss <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxDailyLoss), "Maximun daily loss shoul be positive");
            }
            if (maxRiskPercentPerTrade <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maxRiskPercentPerTrade), " Maximum risk per trade should be positive");
            }
            if (maxRiskPercentPerTrade >= 100)
            {
                throw new ArgumentOutOfRangeException(nameof(maxRiskPercentPerTrade), "Cannot risk all Amount per trade");
            }
            
            MaxRiskPercentPerTrade = maxRiskPercentPerTrade;
            AccountCapital = accountCapital;
            MaxDailyLoss = maxDailyLoss;
            

        }


    }
}

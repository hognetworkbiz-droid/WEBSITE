using HOGNetwork.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace HOGNetwork.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        await context.Database.EnsureCreatedAsync();

        if (!await roleManager.RoleExistsAsync("Admin"))
        {
            await roleManager.CreateAsync(new IdentityRole("Admin"));
        }

        var adminEmail = "admin@hognetwork.com";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            adminUser = new IdentityUser { UserName = "admin", Email = adminEmail, EmailConfirmed = true };
            await userManager.CreateAsync(adminUser, "Admin@123");
            await userManager.AddToRoleAsync(adminUser, "Admin");
        }

        if (!context.AdminSettings.Any())
        {
            context.AdminSettings.Add(new AdminSetting
            {
                SiteName = "HOG Network",
                LogoUrl = "/images/logo.svg",
                WifiConnectUrl = "http://192.168.1.253",
                ContactEmail = "admin@hognetwork.com",
                WhatsAppPhone = "+2349120461800",
                BankName = "OPAY BANK",
                AccountNumber = "6142233479",
                AccountName = "KIZZY COMMUNICATION LINK",
                ManualNotificationText = "Welcome to HOG Network! Please contact admin on WhatsApp after payment for your voucher code.",
                PaystackPublicKey = "pk_test_your_public_key",
                PaystackSecretKey = "sk_test_your_secret_key",
                PaystackWebhookSecret = "whsec_test_webhook_secret",
                PaystackCallbackUrl = "https://yourdomain.com/paystack/callback"
            });
            await context.SaveChangesAsync();
        }
    }
}

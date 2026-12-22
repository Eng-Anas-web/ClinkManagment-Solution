
using ClinkManagment.Context;
using ClinkManagment.DataSeed;
using Microsoft.EntityFrameworkCore;

namespace ClinkManagment
{
    public static class ProgramExtension
    {
        // الميثود دي Extension Method للـ WebApplication.
        // وظيفتها تنفيذ الـ Migrations المعلقة على قاعدة البيانات،
        // وبعدها إضافة البيانات الأساسية باستخدام Data Seeder.
        public static async Task MigrationAndSeedAsync(this WebApplication app)
        {
            // بنعمل Scope جديد عشان نقدر نستخدم الخدمات
            // اللي مسجلة في Dependency Injection بنظام Scoped
            // زي الـ DbContext.
            using var scope = app.Services.CreateScope();

            // بنجيب نسخة من ClincDbContext من الـ DI Container.
            // والـ DbContext هو المسؤول عن التعامل مع قاعدة البيانات.
            var dbContext = scope.ServiceProvider
                .GetRequiredService<ClincDbContext>();

            // بنجيب Logger عشان نسجل رسائل توضح
            // إيه اللي بيحصل أثناء تنفيذ الـ Migrations والـ Seeding.
            var logger = scope.ServiceProvider
                .GetRequiredService < ILogger <ClincDbContext>>();

            // بنجيب أسماء الـ Migrations الموجودة في المشروع
            // ولكن لسه ما اتطبقتش على قاعدة البيانات.
            // يعني التغييرات اللي لسه مستنية التنفيذ.
            var pending = (await dbContext.Database
                .GetPendingMigrationsAsync()).ToList();

            // بنتأكد هل فيه Migrations معلقة ولا لأ.
            // لو عددها أكبر من صفر، يبقى فيه تغييرات محتاجة تتطبق.
            if (pending.Count > 0)
            {
                // بنسجل في الـ Logs عدد الـ Migrations
                // اللي لسه محتاجة تتنفذ.
                logger.LogInformation(
                    $"Applying {pending.Count} pending Migrations");

                // بنطبق كل الـ Migrations المعلقة على قاعدة البيانات.
                // وده ممكن ينشئ جداول جديدة أو يضيف أعمدة
                // أو ينفذ تعديلات أخرى على تصميم قاعدة البيانات.
                await dbContext.Database.MigrateAsync();
            }

            // بنحدد مسار مجلد ملفات JSON اللي هنقرأ منها البيانات.
            // ContentRootPath هو المسار الأساسي للمشروع أثناء التشغيل.
            // وبعده بنحدد مجلد DataSeed ثم مجلد Files.
            var filesPath = Path.Combine(
                app.Environment.ContentRootPath,
                "DataSeed",
                "Files");

            // بنشغل الـ Data Seeder عشان يقرأ البيانات من ملفات JSON
            // ويضيف البيانات الأساسية داخل جداول قاعدة البيانات.
            // بنبعت له:
            // 1- dbContext للتعامل مع قاعدة البيانات.
            // 2- filesPath للوصول إلى ملفات JSON.
            // 3- logger لتسجيل المعلومات والأخطاء.
            await ClincDataSeeder.SeedAsync(
                dbContext,
                filesPath,
                logger);
        }
    }
}

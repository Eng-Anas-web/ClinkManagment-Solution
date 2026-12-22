using ClinkManagment.Context;
using ClinkManagment.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace ClinkManagment.DataSeed
{
 
    public static class ClincDataSeeder
    {
        // الدالة الرئيسية اللي بتعمل Seed للبيانات
        // بتاخد: الـ DbContext + مسار الملفات + Logger + CancellationToken
        public static async Task SeedAsync(ClincDbContext dbContext, string PathFile, ILogger logger, CancellationToken ct = default)
        {
            // لو جدول العيادات فاضي، نعبّيه من ملف JSON
            if (!await dbContext.Clincs.AnyAsync())
            {
                // بنقرأ بيانات العيادات من ملف Clink.json
                var clincs = LoadFromJson<Clincs>("Clink.json", PathFile);

                // بنضيف كل العيادات دفعة واحدة
                dbContext.Clincs.AddRange(clincs);

                // بنسجل في الـ Logger إننا ضفنا عدد معين من العيادات
                logger.LogInformation($"Seeded {clincs.Count} clincs");
            }

            // لو جدول الدكاترة فاضي، نعبّيه من ملف JSON
            if (!await dbContext.Doctors.AnyAsync())
            {
                // بنقرأ بيانات الدكاترة من ملف Doctors.json
                var doctors = LoadFromJson<Doctor>("Doctors.json", PathFile);

                // بنضيف كل الدكاترة دفعة واحدة
                dbContext.Doctors.AddRange(doctors);

                // بنسجل في الـ Logger إننا ضفنا عدد معين من الدكاترة
                logger.LogInformation($"Seeded {doctors.Count} doctors");
            }

            // لو في أي تغييرات حصلت في الـ DbContext، نحفظها في قاعدة البيانات
            if (dbContext.ChangeTracker.HasChanges())
            {
                await dbContext.SaveChangesAsync(ct);
            }
        }

        // دالة عامة (Generic) بتقرأ بيانات من ملف JSON وتحولها لـ List من أي نوع
        public static List<T> LoadFromJson<T>(string fileName, string FolderName)
        {
            // بنركب المسار الكامل للملف (المجلد + اسم الملف)
            var path = Path.Combine(FolderName, fileName);

            // لو الملف مش موجود، نرمي Exception
            if (!File.Exists(path))
            {
                throw new FileNotFoundException($"Seed File Not Found {path}");
            }
           

            // إعدادات قراءة الـ JSON (بتتجاهل حالة الحروف Capital/Small)
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            // السماح بتحويل قيم Enum المكتوبة كنص في JSON

            options.Converters.Add(new JsonStringEnumConverter()); 

            // بنقرأ الملف ونحوله لـ List<T>، ولو فشل بيرجع List فاضية
            return JsonSerializer.Deserialize<List<T>>(File.ReadAllText(path), options) ?? [];
        }
    }
}
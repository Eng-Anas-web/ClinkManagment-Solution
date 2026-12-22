// استدعاء الكلاسات اللي بتمثل الجداول (Entities)
using ClinkManagment.Entities;

// استدعاء مكتبة Entity Framework Core
using Microsoft.EntityFrameworkCore;

// استدعاء المكتبة اللي بتساعدنا نكتب إعدادات الجداول (Configurations)
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinkManagment.Configrations
{
    // كلاس إعدادات جدول الدكاترة
    // بيطبق واجهة IEntityTypeConfiguration عشان الـ EF Core يقدر يستخدمه تلقائيًا
    public class DoctorConfigration : IEntityTypeConfiguration<Doctor>
    {
        // الدالة دي بتحدد قواعد وأعدادات جدول الدكاترة
        public void Configure(EntityTypeBuilder<Doctor> builder)
        {
            // الاسم الكامل: مطلوب ومش ممكن يكون فاضي، وأقصى طول 100 حرف
            builder.Property(d => d.FullName).IsRequired().HasMaxLength(100);

            // الإيميل: مطلوب، أقصى طول 100 حرف
            builder.Property(d => d.Email).IsRequired().HasMaxLength(100);

            // عمل Index على الإيميل وخليه Unique (مفيش دكتورين بنفس الإيميل)
            builder.HasIndex(d => d.Email).IsUnique();

            // رقم التليفون: مطلوب، أقصى طول 20 حرف
            builder.Property(d => d.Phone).IsRequired().HasMaxLength(20);

            // عمل Index على رقم التليفون وخليه Unique (مفيش دكتورين بنفس الرقم)
            builder.HasIndex(d => d.Phone).IsUnique();

            // اللقب (Title): مطلوب، بيتم تحويله لـ String، وأقصى طول 20 حرف
            builder.Property(d => d.Title).IsRequired().HasConversion<string>().HasMaxLength(20);
        }
    }
}
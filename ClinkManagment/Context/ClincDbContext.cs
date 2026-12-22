// استدعاء الكلاسات اللي بتمثل الجداول (Entities)
using ClinkManagment.Entities;

// استدعاء مكتبة Entity Framework Core
using Microsoft.EntityFrameworkCore;

// استدعاء مكتبة Reflection عشان نقدر نقرأ الـ Assembly
using System.Reflection;

namespace ClinkManagment.Context
{
    // الكلاس الرئيسي اللي بيمثل قاعدة البيانات كلها (DbContext)
    public class ClincDbContext : DbContext
    {
        // الكونستركتور اللي بياخد إعدادات الاتصال بقاعدة البيانات
        // وبيررها للـ base class عشان يشتغل مع Dependency Injection
        public ClincDbContext(DbContextOptions<ClincDbContext> options) : base(options)
        {

        }

        // الدالة دي بتتنفذ لما الـ EF Core بيبدأ يبني شكل قاعدة البيانات
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // بيطبق كل الـ Configurations الموجودة في المشروع تلقائيًا
            // بدل ما تكتبها واحدة واحدة جوه الدالة دي
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }

        // بيمثل جدول العيادات في قاعدة البيانات
        public DbSet<Clincs> Clincs { get; set; }

        // بيمثل جدول الدكاترة في قاعدة البيانات
        public DbSet<Doctor> Doctors { get; set; }

    }
}
using Microsoft.EntityFrameworkCore;
using WebAppCleanArch.Domain.Models;

namespace WebAppCleanArch.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        DbSet<Student> Students { get; }
        DbSet<Course> Courses { get; }
        DbSet<StudentCourse> StudentCourses { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
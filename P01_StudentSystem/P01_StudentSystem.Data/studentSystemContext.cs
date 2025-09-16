using Microsoft.EntityFrameworkCore;
using P01_StudentSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace P01_StudentSystem.Data

{
    class studentSystemContext :DbContext
    {
        public DbSet<Student>Students {  get; set; }
        public DbSet<Course>Courses {  get; set; }
        public DbSet<Resource> Resources{  get; set; }
        public DbSet<HomeWork> HomeWorks {  get; set; }
        public DbSet<StudentCourse>StudentCourses { get; set; }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            optionsBuilder.UseSqlServer("Data Source=.;DataBase=task9;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
        } 

    }
}

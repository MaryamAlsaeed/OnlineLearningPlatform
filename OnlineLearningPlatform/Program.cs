using Microsoft.EntityFrameworkCore;
using OnlineLearningPlatform.Enums;
using OnlineLearningPlatform.Models;
using OnlineLearningPlatform.OnlinePlatformDbContext;

namespace OnlineLearningPlatform
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            using var context = new AppDbContext();

            #region Create operations
            Console.WriteLine("------------- Create -------------");

            //adding instructor:
            Instructor instructor = new Instructor()
            {
                FullName = "Ahmed Tarek",
                Email = "ahmed@platform.com",
                Bio = ".NET Instructor",
                JoinedAt = DateTime.Now
            };
            Console.WriteLine($"Instructor State Before Add: {context.Entry(instructor).State}"); // Detached
            await context.Instructors.AddAsync(instructor);
            Console.WriteLine($"Instructor State After Add: {context.Entry(instructor).State}");  // Added
            await context.SaveChangesAsync();
            Console.WriteLine($"Instructor State After Save: {context.Entry(instructor).State}"); // Unchanged
            Console.WriteLine($"Generated Instructor Id: {instructor.Id}\n");

            //adding course:
            int targetInstructorId = 1;
            int targetCategoryId = 2;

            bool instructorExists = await context.Instructors.AnyAsync(i => i.Id == targetInstructorId);
            bool categoryExists = await context.Categories.AnyAsync(c => c.Id == targetCategoryId);

            if (instructorExists && categoryExists)
            {
                Courses course = new Courses()
                {
                    Title = "Web API Course",
                    Price = 800m,
                    Level = CourseLevel.Intermediate,
                    IsPublished = false,
                    PublishedAt = null
                };
                Console.WriteLine($"Course State Before Add: {context.Entry(course).State}"); // Detached
                await context.Courses.AddAsync(course);
                Console.WriteLine($"Course State After Add: {context.Entry(course).State}");  // Added
                await context.SaveChangesAsync();
                Console.WriteLine($"Course State After Save: {context.Entry(course).State}"); // Unchanged
                Console.WriteLine($"Generated Course Id: {course.Id}");
            }
            else
            {
                Console.WriteLine("Instructor or Category does not exist.");
            }

            // Add several students 

            List<Students> students = new List<Students>()
            {
                 new Students { FullName = "Sara Ali", Email = "sara@mail.com", DateOfBirth = new DateTime(2004, 5, 10) },
                 new Students { FullName = "Omar Adel", Email = "omar@mail.com", DateOfBirth = new DateTime(2003, 8, 15) },
                 new Students { FullName = "Nour Tarek", Email = "nour@mail.com", DateOfBirth = new DateTime(2005, 1, 20) }
            };
            await context.Students.AddRangeAsync(students);
            await context.SaveChangesAsync();

            foreach (var s in students)
            {
                Console.WriteLine($"Student: {s.FullName} | State: {context.Entry(s).State} | Generated Id: {s.Id}");
            }
            Console.WriteLine();


            // 4. Enroll a student

            int enrollStudentId = 1;
            int enrollCourseId = 1;

            var student = await context.Students.FindAsync(enrollStudentId);
            var targetCourse = await context.Courses.FindAsync(enrollCourseId);

            if (student is null)
            {
                Console.WriteLine("Refused: Student not found.\n");
            }
            else if (targetCourse is null)
            {
                Console.WriteLine("Refused: Course not found.\n");
            }
            else if (!targetCourse.IsPublished)
            {
                Console.WriteLine("Refused: Course is not published.\n");
            }
            else if (await context.Enrollments.AnyAsync(e => e.StudentId == enrollStudentId && e.CourseId == enrollCourseId))
            {
                Console.WriteLine("Refused: Student is already enrolled in this course.\n");
            }
            else
            {
                Enrollment enrollment = new Enrollment()
                {
                    StudentId = enrollStudentId,
                    CourseId = enrollCourseId,
                    EnrolledAt = DateTime.Now,
                    ProgressPercentage = 0,
                    Status = EnrollmentStatus.Active
                };
                Console.WriteLine($"Enrollment State Before Add: {context.Entry(enrollment).State}"); // Detached
                await context.Enrollments.AddAsync(enrollment);
                Console.WriteLine($"Enrollment State After Add: {context.Entry(enrollment).State}");  // Added
                await context.SaveChangesAsync();
                Console.WriteLine($"Enrollment State After Save: {context.Entry(enrollment).State}"); // Unchanged
                Console.WriteLine($"Student {student.FullName} enrolled in {targetCourse.Title} successfully!\n");
            }
            #endregion

            #region Read
            Console.WriteLine("------------- Read -------------");

            // 1. Find a course 

            var courseById = await context.Courses.FindAsync(1);
            if (courseById is not null)
            {
                Console.WriteLine($"Find(1): {courseById.Title} | State: {context.Entry(courseById).State}");
            }
            else
            {
                Console.WriteLine("Find(1): not found");
            }

            var courseByTitle = await context.Courses.FirstOrDefaultAsync(c => c.Title == "EF Core In Depth");
            if (courseByTitle is not null)
                Console.WriteLine($"FirstOrDefault: {courseByTitle.Title} (Id: {courseByTitle.Id}) | State: {context.Entry(courseByTitle).State}\n");
            else
                Console.WriteLine("FirstOrDefault: not found\n");
            #endregion


            #region Update
            Console.WriteLine("------------- Update -------------");

            // 1. Change a price
            var courseToUpdate = await context.Courses.FindAsync(1);
            if (courseToUpdate is not null)
            {
                Console.WriteLine($"Course State Before Modify: {context.Entry(courseToUpdate).State}"); // Unchanged
                courseToUpdate.Price = 650m;
                Console.WriteLine($"Course State After Modify: {context.Entry(courseToUpdate).State}");  // Modified
                Console.WriteLine($"Original Price: {context.Entry(courseToUpdate).OriginalValues["Price"]}");
                Console.WriteLine($"Current Price: {context.Entry(courseToUpdate).CurrentValues["Price"]}");

                await context.SaveChangesAsync();
                Console.WriteLine($"Course State After Save: {context.Entry(courseToUpdate).State}\n");  // Unchanged
            }
            else
            {
                Console.WriteLine("Course not found.\n");
            }


            // 2. Update progress 
            int studentIdForProgress = 1;
            int courseIdForProgress = 1;
            int newProgress = 100;

            if (newProgress < 0 || newProgress > 100)
            {
                Console.WriteLine($"Invalid progress ({newProgress}%): Must be between 0 and 100.\n");
            }
            else
            {
                var enrollmentToUpdate = await context.Enrollments.FindAsync(studentIdForProgress, courseIdForProgress);
                if (enrollmentToUpdate is not null)
                {
                    Console.WriteLine($"Enrollment State Before Modify: {context.Entry(enrollmentToUpdate).State}"); // Unchanged
                    enrollmentToUpdate.ProgressPercentage = newProgress;
                    if (newProgress == 100)
                    {
                        enrollmentToUpdate.Status = EnrollmentStatus.Completed;
                    }
                    Console.WriteLine($"Enrollment State After Modify: {context.Entry(enrollmentToUpdate).State}");  // Modified

                    await context.SaveChangesAsync();
                    Console.WriteLine($"Enrollment State After Save: {context.Entry(enrollmentToUpdate).State} | Status: {enrollmentToUpdate.Status}\n");
                }
                else
                {
                    Console.WriteLine("Enrollment not found.\n");
                }
            }
            // 3. Publish a course 
            var courseToPublish = await context.Courses.FindAsync(3);
            if (courseToPublish is not null)
            {
                Console.WriteLine($"Course State Before Publish: {context.Entry(courseToPublish).State}"); // Unchanged
                courseToPublish.IsPublished = true;
                courseToPublish.PublishedAt = DateTime.Now;
                Console.WriteLine($"Course State After Publish: {context.Entry(courseToPublish).State}");  // Modified

                await context.SaveChangesAsync();
                Console.WriteLine($"Course '{courseToPublish.Title}' published at {courseToPublish.PublishedAt} | State: {context.Entry(courseToPublish).State}\n");
            }
            else
            {
                Console.WriteLine("Course to publish not found.\n");
            }
            #endregion

            #region Delete
            Console.WriteLine("------------- Delete -------------");

            // 1. Unenroll (Delete an enrollment using its composite key)
            var enrollmentToDelete = await context.Enrollments.FindAsync(1, 1);
            if (enrollmentToDelete is not null)
            {
                Console.WriteLine($"Enrollment State Before Remove: {context.Entry(enrollmentToDelete).State}"); // Unchanged
                context.Enrollments.Remove(enrollmentToDelete);
                Console.WriteLine($"Enrollment State After Remove: {context.Entry(enrollmentToDelete).State}");  // Deleted

                await context.SaveChangesAsync();
                Console.WriteLine($"Enrollment State After Save: {context.Entry(enrollmentToDelete).State}\n");  // Detached
            }
            else
            {
                Console.WriteLine("Enrollment to delete not found.\n");
            }

            // 2. Delete a category 
            var parentCategory = await context.Categories.FindAsync(1);
            if (parentCategory is not null)
            {
                try
                {
                    context.Categories.Remove(parentCategory);
                    await context.SaveChangesAsync();
                }
                catch (DbUpdateException ex)
                {
                    context.Entry(parentCategory).State = EntityState.Unchanged;
                    Console.WriteLine($"[Unsafe Delete] Caught DbUpdateException: {ex.InnerException?.Message ?? ex.Message}\n");
                }
            }
            #endregion
        }
    } 
}
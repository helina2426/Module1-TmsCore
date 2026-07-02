using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        var sw = Stopwatch.StartNew();

        // ==============================
        // EXERCISE 6: PERFORMANCE TEST
        // ==============================

        for (int i = 0; i < 5; i++)
        {
            Thread.Sleep(300);
        }
        Console.WriteLine($"Blocking sequential: {sw.ElapsedMilliseconds}ms");

        sw.Restart();

        for (int i = 0; i < 5; i++)
        {
            await Task.Delay(300);
        }
        Console.WriteLine($"Async sequential: {sw.ElapsedMilliseconds}ms");

        sw.Restart();

        var tasks = Enumerable.Range(0, 5)
            .Select(_ => Task.Delay(300));

        await Task.WhenAll(tasks);

        Console.WriteLine($"Async parallel: {sw.ElapsedMilliseconds}ms");


        // ==============================
        // EXERCISE 6: FETCH DATA
        // ==============================

        async Task<Student> FetchStudentAsync(string id)
        {
            Console.WriteLine($"Fetching {id}...");
            await Task.Delay(300);

            return new Student
            {
                Id = id,
                Name = $"Student-{id}",
                Age = 20,
                GPA = id switch
                {
                    "S1" => 3.8m,
                    "S2" => 2.4m,
                    "S3" => 3.5m,
                    "S4" => 1.9m,
                    "S5" => 3.2m,
                    _ => 2.5m
                }
            };
        }

        async Task<Course> FetchCourseAsync(string code)
        {
            Console.WriteLine($"Fetching course {code}...");
            await Task.Delay(200);

            return new Course
            {
                Code = code,
                Title = $"Course-{code}",
                Capacity = code switch
                {
                    "CRS-101" => 25,
                    "CRS-201" => 30,
                    "CRS-301" => 15,
                    _ => 2
                }
            };
        }

        // ==============================
        // PARALLEL LOADING
        // ==============================

        sw.Restart();

        string[] studentIds = ["S1", "S2", "S3", "S4", "S5"];
        string[] courseCodes = ["CRS-101", "CRS-201", "CRS-301"];

        var studentTasks = studentIds.Select(FetchStudentAsync);
        var courseTasks = courseCodes.Select(FetchCourseAsync);

        Student[] students = await Task.WhenAll(studentTasks);
        Course[] courses = await Task.WhenAll(courseTasks);

        Console.WriteLine($"\nLoaded {students.Length} students and {courses.Length} courses in {sw.ElapsedMilliseconds}ms");

        foreach (var s in students)
        {
            Console.WriteLine($"{s.Name} GPA: {s.GPA}");
        }


        // ==============================
        // EXERCISE 6B: ENROLLMENT ENGINE
        // ==============================

        var enrollService = new EnrollmentService();
        var enrollCourse = new Course
        {
            Code = "CRS-101",
            Title = "C# Mastery",
            Capacity = 2
        };

        var enrollments = new List<EnrollmentRecord>();
        var failures = new List<string>();

        sw.Restart();

        foreach (var student in students)
        {
            try
            {
                var record = enrollService.ProcessRegistration(student, enrollCourse);

                enrollCourse.EnrolledCount++;
                enrollments.Add(record);

                Console.WriteLine($"Enrolled: {student.Name}");
            }
            catch (InvalidOperationException ex)
            {
                failures.Add($"{student.Name}: {ex.Message}");
                Console.WriteLine($"Rejected: {student.Name} {ex.Message}");
            }
        }

        // ==============================
        // FINAL REPORT (EXERCISE 7B)
        // ==============================

        sw.Stop();

        decimal classAverage = students.Length > 0
            ? students.Average(s => s.GPA)
            : 0m;

        Console.WriteLine("\n========== ENROLLMENT SUMMARY ==========");
        Console.WriteLine($"Total students loaded: {students.Length}");
        Console.WriteLine($"Successful enrollments: {enrollments.Count}");
        Console.WriteLine($"Failed enrollments: {failures.Count}");
        Console.WriteLine($"Class average GPA: {classAverage:F2}");
        Console.WriteLine($"Total elapsed time: {sw.ElapsedMilliseconds}ms");

        Console.WriteLine("\n--- Failure Details ---");
        foreach (var f in failures)
        {
            Console.WriteLine(f);
        }

        Console.WriteLine("========================================");
    }
}
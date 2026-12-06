
using Cassandra;
using MIS_CassandraTask.NewFolder;

namespace MIS_CassandraTask
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            CassandraDataAccess2 db = new CassandraDataAccess2();

            // Q1
            await db.CreateTable();

            // Q2
            await db.InsertData();

            // Q3
            await db.UpdateGrade();

            // Q4
            await db.DeleteRow();

            // Q5
            await db.ShowCoursesDescending();

            // Q6
            await db.CreateMaterializedView();

            // Show final data
            await db.ShowAllData();

            await Task.Delay(5000);
            await db.ShowCoursesByName();

            Console.WriteLine("\nAll backend tasks completed.");


            // Direct connection to Cassandra
            var cluster = Cluster.Builder()
                .AddContactPoint("127.0.0.1")
                .Build();

            var session = cluster.Connect();


            // Select Keyspace
            await session.ExecuteAsync(
                new SimpleStatement(
                    "USE university_cassandra;"
                ));


            // Insert extra enrollment
            string query = @"
                INSERT INTO course_enrollments
                (student_id, course_id, student_name, course_name, grade)
                VALUES (?, ?, ?, ?, ?);
            ";

            var prepared = await session.PrepareAsync(query);

            await session.ExecuteAsync(
                prepared.Bind(
                    104,
                    40,
                    "Saif",
                    "Python",
                    70.0
                )
            );

            Console.WriteLine("Inserted successfully.");


            // Show the extra inserted data
            var result = await session.ExecuteAsync(
                new SimpleStatement(
                    "SELECT * FROM course_enrollments WHERE student_id = 104;"
                )
            );

            foreach (var row in result)
            {
                Console.WriteLine(
                    $"StudentId: {row.GetValue<int>("student_id")}, " +
                    $"CourseId: {row.GetValue<int>("course_id")}, " +
                    $"Name: {row.GetValue<string>("student_name")}, " +
                    $"Course: {row.GetValue<string>("course_name")}, " +
                    $"Grade: {row.GetValue<double>("grade")}"
                );
            }


            // Update
            // await session.ExecuteAsync(
            //     new SimpleStatement(
            //         "UPDATE course_enrollments SET grade = 80.0 " +
            //         "WHERE student_id = 104 AND course_id = 40;"
            //     )
            // );


            // Delete
            // await session.ExecuteAsync(
            //     new SimpleStatement(
            //         "DELETE FROM course_enrollments " +
            //         "WHERE student_id = 104 AND course_id = 40;"
            //     )
            // );


            await session.ShutdownAsync();
            cluster.Dispose();

            Console.ReadLine();
        }
    }
}

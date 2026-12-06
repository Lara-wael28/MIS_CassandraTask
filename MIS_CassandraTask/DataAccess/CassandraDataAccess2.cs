using Cassandra;
using System;
using System.Collections.Generic;
using System.Text;

namespace MIS_CassandraTask.NewFolder
{
    public class CassandraDataAccess2
    {
        private readonly Cluster cluster;
        private readonly ISession session;

        public CassandraDataAccess2()
        {
            // Connect to Cassandra running locally
            cluster = Cluster.Builder()
                .AddContactPoint("127.0.0.1")
                .Build();

            // Connect without specifying keyspace first
            session = cluster.Connect();
        }


        // ==========================================
        // Q1 - Create Keyspace and Table
        // ==========================================
        public async Task CreateTable()
        {
            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE KEYSPACE IF NOT EXISTS university_cassandra
                WITH replication = {
                    'class': 'SimpleStrategy',
                    'replication_factor': 1
                };
            "));

            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE TABLE IF NOT EXISTS university_cassandra.course_enrollments
                (
                    student_id int,
                    course_id int,
                    student_name text,
                    course_name text,
                    grade double,

                    PRIMARY KEY (student_id, course_id)
                );
            "));

            Console.WriteLine("Keyspace and table created successfully.");
        }


        // ==========================================
        // Q2 - Insert 5 Rows
        // ==========================================
        public async Task InsertData()
        {
            string query = @"
                INSERT INTO university_cassandra.course_enrollments
                (student_id, course_id, student_name, course_name, grade)
                VALUES (?, ?, ?, ?, ?);
            ";

            var preparedStatement =
                await session.PrepareAsync(query);


            await session.ExecuteAsync(
                preparedStatement.Bind(
                    101,
                    10,
                    "Lara",
                    "Database",
                    92.5
                ));


            await session.ExecuteAsync(
                preparedStatement.Bind(
                    101,
                    20,
                    "Lara",
                    "Networks",
                    88.0
                ));


            await session.ExecuteAsync(
                preparedStatement.Bind(
                    102,
                    10,
                    "Mazen",
                    "Database",
                    85.5
                ));


            await session.ExecuteAsync(
                preparedStatement.Bind(
                    102,
                    30,
                    "Mazen",
                    "Software Engineering",
                    91.0
                ));


            await session.ExecuteAsync(
                preparedStatement.Bind(
                    103,
                    20,
                    "Omar",
                    "Networks",
                    78.5
                ));


            Console.WriteLine("5 rows inserted successfully.");
        }


        // ==========================================
        // Q3 - Update
        // ==========================================
        public async Task UpdateGrade()
        {
            string query = @"
                UPDATE university_cassandra.course_enrollments
                SET grade = ?
                WHERE student_id = ?
                AND course_id = ?;
            ";

            var preparedStatement =
                await session.PrepareAsync(query);

            await session.ExecuteAsync(
                preparedStatement.Bind(
                    94.0,
                    101,
                    20
                ));

            Console.WriteLine("Grade updated successfully.");
        }


        // ==========================================
        // Q4 - Delete
        // ==========================================
        public async Task DeleteRow()
        {
            string query = @"
                DELETE FROM university_cassandra.course_enrollments
                WHERE student_id = ?
                AND course_id = ?;
            ";

            var preparedStatement =
                await session.PrepareAsync(query);

            await session.ExecuteAsync(
                preparedStatement.Bind(
                    103,
                    20
                ));

            Console.WriteLine("Row deleted successfully.");
        }


        // ==========================================
        // Q5 - Select Descending
        // ==========================================
        public async Task ShowCoursesDescending()
        {
            string query = @"
                SELECT *
                FROM university_cassandra.course_enrollments
                WHERE student_id = ?
                ORDER BY course_id DESC;
            ";

            var preparedStatement =
                await session.PrepareAsync(query);

            var result = await session.ExecuteAsync(
                preparedStatement.Bind(101)
            );


            Console.WriteLine("\nCourses for Student 101 - DESC:");

            foreach (var row in result)
            {
                Console.WriteLine(
                    $"StudentId: {row.GetValue<int>("student_id")}, " +
                    $"CourseId: {row.GetValue<int>("course_id")}, " +
                    $"Student: {row.GetValue<string>("student_name")}, " +
                    $"Course: {row.GetValue<string>("course_name")}, " +
                    $"Grade: {row.GetValue<double>("grade")}"
                );
            }
        }


        // ==========================================
        // Q6 - Materialized View
        // ==========================================
        public async Task CreateMaterializedView()
        {
            await session.ExecuteAsync(new SimpleStatement(@"
                CREATE MATERIALIZED VIEW IF NOT EXISTS
                university_cassandra.courses_by_name AS

                SELECT *
                FROM university_cassandra.course_enrollments

                WHERE course_name IS NOT NULL
                AND student_id IS NOT NULL
                AND course_id IS NOT NULL

                PRIMARY KEY (
                    course_name,
                    student_id,
                    course_id
                );
            "));

            Console.WriteLine("Materialized view created successfully.");
        }


        // ==========================================
        // Show data
        // ==========================================
        public async Task ShowAllData()
        {
            string query = @"
                SELECT *
                FROM university_cassandra.course_enrollments;
            ";

            var result =
                await session.ExecuteAsync(
                    new SimpleStatement(query)
                );


            Console.WriteLine("\n===== Course Enrollments =====");

            foreach (var row in result)
            {
                Console.WriteLine(
                    $"StudentId: {row.GetValue<int>("student_id")}, " +
                    $"CourseId: {row.GetValue<int>("course_id")}, " +
                    $"Student: {row.GetValue<string>("student_name")}, " +
                    $"Course: {row.GetValue<string>("course_name")}, " +
                    $"Grade: {row.GetValue<double>("grade")}"
                );
            }
        }


        // ==========================================
        // Show Materialized View
        // ==========================================
        public async Task ShowCoursesByName()
        {
            string query = @"
                SELECT *
                FROM university_cassandra.courses_by_name
                WHERE course_name = ?;
            ";

            var preparedStatement =
                await session.PrepareAsync(query);

            var result =
                await session.ExecuteAsync(
                    preparedStatement.Bind("Database")
                );


            Console.WriteLine(
                "\n===== Database Course ====="
            );

            foreach (var row in result)
            {
                Console.WriteLine(
                    $"StudentId: {row.GetValue<int>("student_id")}, " +
                    $"CourseId: {row.GetValue<int>("course_id")}, " +
                    $"Student: {row.GetValue<string>("student_name")}, " +
                    $"Course: {row.GetValue<string>("course_name")}, " +
                    $"Grade: {row.GetValue<double>("grade")}"
                );
            }
        }
    }
}

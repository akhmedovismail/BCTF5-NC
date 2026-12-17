namespace BCTF5_NC
{
    internal class Exercise3
    {
        public static void Run()
        {
            string[] students =
            {
"Nika",
"Giorgi",
"Ana",
"Mariam",
"Luka"
};

            Console.WriteLine("Student List:");

            foreach (string student in students)
            {
                Console.WriteLine(student);
            }

            Console.WriteLine($"Total students: {students.Length}");

            Console.WriteLine("Students with numbers:");

            for (int i = 0; i < students.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {students[i]}");
            }

            Console.WriteLine("Students with more than 4 characters:");

            foreach (string student in students)
            {
                if (student.Length > 4)
                {
                    Console.WriteLine(student);
                }
            }
        }
    }
}
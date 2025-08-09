using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UI.WPF.Modern.Demo
{
    [PropertyChanged.AddINotifyPropertyChangedInterface]
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitData();

            this.DataContext = this;
            InitializeComponent();
        }

        
        public List<School> AllSchools { get; set; } = new List<School>();

        public List<int> LeftItemSource { get; set; } = new List<int>();

        public School RightSource { get; set; } = new School();


        private void RadioButton_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is RadioButton rb && rb.Tag is int nIdx)
            {
                RightSource = AllSchools[nIdx];
            }
        }


        private void InitData()
        {
            AllSchools = new List<School>
            {
                GenerateSchool(2, 3),
                               
                GenerateSchool(2, 5),
                               
                GenerateSchool(2, 2),
            };

            LeftItemSource = Enumerable.Range(0, AllSchools.Count).ToList();
        }

        private School GenerateSchool(int classesCount, int studentCount)
        {
            Random rand = new Random();

            var school = new School();
            school.Name = $"This school have {classesCount} classes";

            for (int i = 0; i < classesCount; i++)
            {
                var classes = new Class();
                classes.Name = $"This class have {studentCount} students";

                for (int j = 0; j < studentCount; j++)
                {
                    var student = new Student
                    {
                        Name = $"Student_{i + 1}_{j + 1}",
                        Age = rand.Next(18, 23)
                    };
                    classes.Students.Add(student);
                }

                school.Classes.Add(classes);
            }

            return school;
        }

        
    }

    public class Student
    {
        public string Name { get; set; } = string.Empty;

        public int Age { get; set; } = 18;
    }


    public class Class
    {
        public string Name { get; set; } = string.Empty;

        public List<Student> Students { get; set; } = new List<Student>();
    }


    public class School
    {
        public string Name { get; set; } = string.Empty;

        public List<Class> Classes { get; set; } = new List<Class>();
    }
}
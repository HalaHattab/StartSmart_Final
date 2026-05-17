using StartSmart.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace StartSmart
{
    public partial class CoursesDetails : Form
    {
        public CoursesDetails()
        {
            InitializeComponent();

            this.BackColor = Color.FromArgb(247, 249, 248);
            button1.BackColor = Color.FromArgb(29, 158, 117);
            button1.ForeColor = Color.White;
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;

            comb.SelectedIndex = 0;
            lbl.Text = "C programming is one of the oldest and most important programming languages, and it is often the first step for beginners who want to learn how coding really works. In this course, you will start by understanding basic concepts like variables, data types, and simple input and output. Then, you will learn how to control the flow of a program using conditions and loops. As you continue, you will explore functions and how to organize your code in a clear and structured way. By the end of the course, you will have a strong foundation that helps you move on to more advanced programming languages and concepts.";
            pictureBox1.BackgroundImage = Properties.Resources.hihhh1;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            lbl3.Text = "C Programming";
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

            string s = comb.SelectedItem.ToString();
            if (s.Equals("Java"))
            {
                lbl.Text = "Java is a popular and powerful programming language that is widely used to build applications for computers, mobile devices, and the web. In this course, you will begin by learning the basic concepts such as variables, data types, and how to write simple programs. Then, you will explore object-oriented programming, which allows you to organize your code using classes and objects. As you progress, you will understand how Java is used to create real-world applications and solve complex problems. By the end of the course, you will have a solid foundation that prepares you for more advanced development skills";
                pictureBox1.BackgroundImage = Properties.Resources.wwwwwww1;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "Java";

            }
            else if (s.Equals("Calculus1"))
            {
                lbl.Text = "Calculus 1 is an introductory mathematics course that helps you understand how things change and move. In this course, you will begin by learning the concept of limits, which is the foundation of calculus. Then, you will study derivatives and how they are used to find rates of change, such as speed and growth. As you continue, you will also explore basic applications of derivatives in real-life problems. By the end of the course, you will have a strong understanding of the core ideas of calculus and be ready for more advanced topics.";
                pictureBox1.BackgroundImage = Properties.Resources.ffffffffff1;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "Calculus1";

            }
            else if (s.Equals("Calculus2"))
            {
                lbl.Text = "Calculus 2 is a continuation of Calculus 1, where you will deepen your understanding of integration and its applications. In this course, you will learn different techniques of integration, such as substitution and integration by parts. You will also explore sequences and series, which help you understand patterns and infinite processes. As you progress, you will see how these concepts are used to solve more complex mathematical problems. By the end of the course, you will have stronger problem-solving skills and a deeper understanding of advanced calculus topics.";
                pictureBox1.BackgroundImage = Properties.Resources.ffffffffff1;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "Calculus2";

            }
            else if (s.Equals("Physics1"))
            {
                lbl.Text = "Physics 1 is an introductory course that helps you understand the basic laws of nature and how objects move. In this course, you will start by learning about motion, forces, and energy, and how they affect everyday life. Then, you will explore concepts like velocity, acceleration, and Newton’s laws of motion. As you continue, you will solve problems that connect theory with real-world situations. By the end of the course, you will have a solid foundation in physics that prepares you for more advanced topics.";
                pictureBox1.BackgroundImage = Properties.Resources.physics1;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "Physics 1";

            }
            else if (s.Equals("Problem Solving"))
            {
                lbl.Text = "Problem Solving is a course that focuses on improving your thinking skills through programming challenges. In this course, you will learn how to analyze problems, break them into smaller steps, and design clear solutions before writing code. You will practice solving different types of questions using programming languages, which helps you build logic and accuracy. As you progress, you will become faster and more confident in handling complex problems. By the end of the course, you will have strong problem-solving skills that are essential for programming and real-world applications.";
                pictureBox1.BackgroundImage = Properties.Resources.geralt_artificial_intelligence_33825071;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "Problem Solving";

            }
            else if (s.Equals("Introduction of IT"))
            {
                lbl.Text = "The Introduction to Information Technology course is designed to give students a basic understanding of computers and technology. In this course, you will learn about using computers, common software, and simple digital tools. You will also understand how technology helps people in work and daily life. The course is easy to follow and focuses on practical skills that everyone can use. By the end, you will feel more comfortable using technology and computers.";
                pictureBox1.BackgroundImage = Properties.Resources.geralt_monitor_1307227;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "Introduction of IT";

            }
            else
            {
                lbl.Text = "C programming is one of the oldest and most important programming languages, and it is often the first step for beginners who want to learn how coding really works. In this course, you will start by understanding basic concepts like variables, data types, and simple input and output. Then, you will learn how to control the flow of a program using conditions and loops. As you continue, you will explore functions and how to organize your code in a clear and structured way. By the end of the course, you will have a strong foundation that helps you move on to more advanced programming languages and concepts.";
                pictureBox1.BackgroundImage = Properties.Resources.hihhh1;
                pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
                lbl3.Text = "C Programming";

            }

        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                   "Keep studying and stay motivated!\n\n" +
                   "You can also check out this link for course summaries and past exams to help you learn faster:\n" +
                   "https://itaicc.site/browse-summaries?fbclid=IwRlRTSARCUPBleHRuA2FlbQIxMQBzcnRjBmFwcF9pZAo2NjI4NTY4Mzc5AAEeLHKDZJVuK_TJ9B7dE2cOvUJHDSc6c_HqAbOJhImCmowRmJX1Z1ScslrBgnk_aem_-gknHhKiEprmrdcB2nE2PA",
                   "Study Tip");


        }

        private void lbl3_Click(object sender, EventArgs e)
        {

        }
    }
}

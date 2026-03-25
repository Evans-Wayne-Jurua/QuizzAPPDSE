using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Controls.Primitives;
using Windows.UI.Xaml.Data;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Media;
using Windows.UI.Xaml.Navigation;

// The Blank Page item template is documented at https://go.microsoft.com/fwlink/?LinkId=402352&clcid=0x409

namespace QuizApplication
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainPage : Page
    {

        private List<QuestionBank> Qn;
        private int currentQuestionIndex;
        private int score;

        private DispatcherTimer timer;
        private int timeleft;
        public MainPage()
        {
            this.InitializeComponent();
            //assign Questions tand options with answer
            //to the database properties
            loadingQuestiontotheUI();
            //We shall send the loaded Questions to UI
            setQuestiontotheUI();
        }

        

        private void loadingQuestiontotheUI()
        {
            Qn = new List<QuestionBank>()
            {
                new QuestionBank() {
                    Questiontextdatasource ="What is the capital city of Uganda",
                    Option1datasource="Nairobi",
                    Option2datasource="Dodoma",
                    Option3datasource="Kigali",
                    Option4datasource="Kampala",
                    CorreectAnswerdatasource=4
            },
                new QuestionBank() {
                    Questiontextdatasource="What is the capital city of Rwanda",
                    Option1datasource="NewYork",
                    Option2datasource="kampala",
                    Option3datasource="Kigali",
                    Option4datasource="Cairo",
                    CorreectAnswerdatasource=3
                },

                new QuestionBank()
                {
                    Questiontextdatasource="What is the capital city of Kenya",
                    Option1datasource="Nairobi",
                    Option2datasource="Kigali",
                    Option3datasource="Kampala",
                    Option4datasource="Dubai",
                    CorreectAnswerdatasource=1
                },
                new QuestionBank()
                {
                    Questiontextdatasource="What is the capital city of UAE",
                    Option1datasource="Nairobi",
                    Option2datasource="Kigali",
                    Option3datasource="Kampala",
                    Option4datasource="Dubai",
                    CorreectAnswerdatasource=4
                }
            };
            }

        private void setQuestiontotheUI()
        {
           if(currentQuestionIndex < Qn.Count)
            {
                //if you have any questions
                var currentQuestion = Qn[currentQuestionIndex];
                questiontextbox.Text = currentQuestion.Questiontextdatasource;
                Option1.Content = currentQuestion.Option1datasource;
                Option2.Content = currentQuestion.Option2datasource;
                Option3.Content = currentQuestion.Option3datasource;
                Option4.Content = currentQuestion.Option4datasource;

                timeleft = 5;
                timer = new DispatcherTimer();
                timer.Interval = TimeSpan.FromSeconds(1);
                timer.Tick += Timer_Tick;
                timer.Start();

            }
            else
            {
                questiontextbox.Text = "MAN QUIZ IS COMPLETED";
                Option1.Visibility = Visibility.Collapsed;
                Option2.Visibility = Visibility.Collapsed;
                Option3.Visibility = Visibility.Collapsed;
                Option4.Visibility = Visibility.Collapsed;

                txtscore.Text = $"You have {score} out of {Qn.Count}";
            }
        }

        private void Timer_Tick(object sender, object e)
        {
            timeleft--;
            txttimerbox.Text = timeleft.ToString();
            if(timeleft < 0)
            {
                timer.Stop();
                currentQuestionIndex++;
                setQuestiontotheUI();
            }
        }

        private void btnsubmit_Click(object sender, RoutedEventArgs e)
        {
            if (Option1.IsChecked == false && Option2.IsChecked == false && Option3.IsChecked==false && Option4.IsChecked == false)
            {
                return;
            }
             var currentQn= Qn[currentQuestionIndex];
            var correctAnswer = currentQn.CorreectAnswerdatasource;

            if(Option1.IsChecked == true && correctAnswer == 1 
                || Option2.IsChecked == true && correctAnswer ==2 
                || Option3.IsChecked ==true && correctAnswer ==3 
                || Option4.IsChecked == true && correctAnswer == 4)
            {
                score++;
                txtresult.Text = "Your Answer is Correct";
            }
            else
            {
                txtresult.Text = "Answer is wrong";
            }

            currentQuestionIndex++;
            setQuestiontotheUI();


        }
    }
}

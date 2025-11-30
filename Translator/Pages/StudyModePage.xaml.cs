using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Translator.Models;

namespace Translator.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudyModePage.xaml
    /// </summary>
    public partial class StudyModePage : Page
    {
        private List<Words> _currentWords;
        private Words _currentWord;
        private Words _correctTranslation;
        private List<Words> _wrongTranslations;
        private Random _random;

        public StudyModePage()
        {
            InitializeComponent();
            _random = new Random();
            LoadCmbData();
        }
        private void LoadCmbData()
        {
            try
            {
                using (var context = new TranslatorDBEntities1())
                {
                    var categories = context.Categories.OrderBy(c => c.CategoryName).Select(c => c.CategoryName).ToList();
                    CmbCategory.ItemsSource = categories;

                    var languages = context.Languages.OrderBy(l => l.LanguageName).Select(l => l.LanguageName).ToList();
                    CmbSourceLanguage.ItemsSource = languages;
                    CmbTargetLanguage.ItemsSource = languages;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            string UserName = TxbUserName.Text.Trim();
            string Category = CmbCategory.Text.Trim();
            string SourceLanguage = CmbSourceLanguage.Text.Trim();
            string TargetLanguage = CmbTargetLanguage.Text.Trim();

            if (string.IsNullOrWhiteSpace(UserName) || string.IsNullOrWhiteSpace(Category) || string.IsNullOrWhiteSpace(SourceLanguage) || string.IsNullOrWhiteSpace(TargetLanguage))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            TxtQuestion.Visibility = Visibility;
            LoadWordsForStudy(Category, SourceLanguage, TargetLanguage);
        }
        private void LoadWordsForStudy(string category, string sourceLanguage, string targetLanguage)
        {
            try
            {
                using (var context = new TranslatorDBEntities1())
                {
                    var categoryObj = context.Categories.FirstOrDefault(c => c.CategoryName == category);
                    var sourceLangObj = context.Languages.FirstOrDefault(l => l.LanguageName == sourceLanguage);
                    var targetLangObj = context.Languages.FirstOrDefault(l => l.LanguageName == targetLanguage);
                    if (sourceLangObj == targetLangObj)
                    {
                        MessageBox.Show("Выберите разные языки!", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                        return;
                    }
                    var wordsQuery = context.Translations
                        .Where(t => t.Words.LanguageID == sourceLangObj.LanguagesID && t.Words.CategoryID == categoryObj.CategoryID && t.Words1.LanguageID == targetLangObj.LanguagesID)
                        .Select(t => t.Words)
                        .Distinct();

                    _currentWords = wordsQuery.ToList();
                    ShowNextQuestion();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке слов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ShowNextQuestion()
        {
            if (_currentWords.Count == 0)
            {
                TxtSourceWord.Visibility = Visibility.Collapsed;
                AnswersPanel.Visibility = Visibility.Collapsed;
                BtnCheckAnswer.Visibility = Visibility.Collapsed;

                TxtResult.Text = "Категория пройдена! Все слова изучены.";
                TxtResult.Foreground = Brushes.Blue; 
                TxtResult.FontSize = 20; 
                TxtResult.Visibility = Visibility.Visible;
                TxtQuestion.Visibility = Visibility.Collapsed;

                return;
            }
            _currentWord = _currentWords[_random.Next(_currentWords.Count)];
            using (var context = new TranslatorDBEntities1())
            {
                _correctTranslation = context.Translations.Where(t => t.SourceWordID == _currentWord.WordID).Select(t => t.Words1).FirstOrDefault();

                var potentialWrongTranslations = context.Words
                    .Where(w => w.LanguageID == _correctTranslation.LanguageID && w.WordID != _correctTranslation.WordID && w.CategoryID == _currentWord.CategoryID)
                    .ToList();
                _wrongTranslations = potentialWrongTranslations.OrderBy(x => _random.Next()).Take(3).ToList();

            }
            TxtSourceWord.Text = _currentWord.WordText;
            TxtSourceWord.Visibility = Visibility.Visible;
            AnswersPanel.Visibility = Visibility.Visible;
            BtnCheckAnswer.Visibility = Visibility.Visible;
            TxtResult.Visibility = Visibility.Collapsed;

            var allAnswers = new List<Words> { _correctTranslation };
            allAnswers.AddRange(_wrongTranslations);
            allAnswers = allAnswers.OrderBy(x => _random.Next()).ToList();

            RadioAnswer1.Content = allAnswers[0].WordText;
            RadioAnswer2.Content = allAnswers[1].WordText;
            RadioAnswer3.Content = allAnswers[2].WordText;
            RadioAnswer4.Content = allAnswers[3].WordText;

            RadioAnswer1.IsChecked = false;
            RadioAnswer2.IsChecked = false;
            RadioAnswer3.IsChecked = false;
            RadioAnswer4.IsChecked = false;
        }
        private void BtnCheckAnswer_Click(object sender, RoutedEventArgs e)
        {
            string UserName = TxbUserName.Text.Trim();
            TranslatorDBEntities1 db = new TranslatorDBEntities1();
            var User = db.Users.Where(u => u.UserName == UserName).FirstOrDefault(); 
            if (User == null)
            {
                var newUser = new Users
                {
                    UserName = UserName,
                    TrueWords = 0,
                    FalseWords = 0
                };
                db.Users.Add(newUser);
                db.SaveChanges();
            }
            RadioButton selectedRadio = null;
            if (RadioAnswer1.IsChecked == true) selectedRadio = RadioAnswer1;
            else if (RadioAnswer2.IsChecked == true) selectedRadio = RadioAnswer2;
            else if (RadioAnswer3.IsChecked == true) selectedRadio = RadioAnswer3;
            else if (RadioAnswer4.IsChecked == true) selectedRadio = RadioAnswer4;

            if (selectedRadio == null)
            {
                MessageBox.Show("Пожалуйста, выберите ответ.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string selectedAnswer = selectedRadio.Content.ToString();
            bool isCorrect = selectedAnswer == _correctTranslation.WordText;

            TxtResult.Visibility = Visibility.Visible;

            if (isCorrect)
            {
                TxtResult.Text = "Правильно!";
                TxtResult.Foreground = Brushes.Green;
                _currentWords.Remove(_currentWord);
                var thisUser = db.Users.Where(u => u.UserName == UserName).FirstOrDefault();
                if (thisUser != null)
                {
                    thisUser.TrueWords += 1;
                    db.SaveChanges();
                }
            }
            else
            {
                TxtResult.Text = $"Неправильно. Правильный ответ: {_correctTranslation.WordText}";
                TxtResult.Foreground = Brushes.Red;
                var thisUser = db.Users.Where(u => u.UserName == UserName).FirstOrDefault();
                if (thisUser != null)
                {
                    thisUser.FalseWords += 1;
                    db.SaveChanges();
                }
            }
            var timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = TimeSpan.FromSeconds(2);
            timer.Tick += (s, args) =>
            {
                timer.Stop();
                ShowNextQuestion();
            };
            timer.Start();
        }
    }
}

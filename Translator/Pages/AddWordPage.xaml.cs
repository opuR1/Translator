using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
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
    /// Логика взаимодействия для AddWordPage.xaml
    /// </summary>
    public partial class AddWordPage : Page
    {
        public AddWordPage()
        {
            InitializeComponent();
        }

        private void AddNewWord_Click(object sender, RoutedEventArgs e)
        {
            string newWordText = tbWord.Text.Trim();
            string wordLanguageName = tbWordLanguage.Text.Trim();
            string translateText = tbTranslate.Text.Trim();
            string translateLanguageName = tbTranslateLanguage.Text.Trim();
            string categoryName = tbCategory.Text.Trim();

            if (string.IsNullOrWhiteSpace(newWordText) || string.IsNullOrWhiteSpace(wordLanguageName) || string.IsNullOrWhiteSpace(translateText) || string.IsNullOrWhiteSpace(translateLanguageName) || string.IsNullOrWhiteSpace(categoryName))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (newWordText.Equals(translateText, System.StringComparison.OrdinalIgnoreCase) && wordLanguageName.Equals(translateLanguageName, System.StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Слово и его перевод не могут быть одинаковыми, если языки совпадают.", "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var context = new TranslatorDBEntities1())
            {
                try
                {
                    var category = context.Categories.FirstOrDefault(c => c.CategoryName == categoryName);
                    if (category == null)
                    {
                        category = new Categories { CategoryName = categoryName };
                        context.Categories.Add(category);
                        context.SaveChanges(); 
                    }

                    var wordLanguage = context.Languages.FirstOrDefault(l => l.LanguageName == wordLanguageName);
                    if (wordLanguage == null)
                    {
                        wordLanguage = new Languages { LanguageName = wordLanguageName };
                        context.Languages.Add(wordLanguage);
                        context.SaveChanges();
                    }

                    var translateLanguage = context.Languages.FirstOrDefault(l => l.LanguageName == translateLanguageName);
                    if (translateLanguage == null)
                    {
                        translateLanguage = new Languages { LanguageName = translateLanguageName };
                        context.Languages.Add(translateLanguage);
                        context.SaveChanges();
                    }

                    var sourceWord = context.Words.FirstOrDefault(w => w.WordText == newWordText && w.LanguageID == wordLanguage.LanguagesID);
                    if (sourceWord == null)
                    {
                        sourceWord = new Words
                        {
                            WordText = newWordText,
                            LanguageID = wordLanguage.LanguagesID,
                            CategoryID = category.CategoryID
                        };
                        context.Words.Add(sourceWord);
                        context.SaveChanges();
                    }

                    var targetWord = context.Words.FirstOrDefault(w => w.WordText == translateText && w.LanguageID == translateLanguage.LanguagesID);
                    if (targetWord == null)
                    {
                        targetWord = new Words
                        {
                            WordText = translateText,
                            LanguageID = translateLanguage.LanguagesID,
                            CategoryID = category.CategoryID
                        };
                        context.Words.Add(targetWord);
                        context.SaveChanges(); 
                    }

                    var existingTranslation = context.Translations.FirstOrDefault(t => t.SourceWordID == sourceWord.WordID && t.TargetWordID == targetWord.WordID);

                    if (existingTranslation == null)
                    {
                        var newTranslation = new Translations
                        {
                            SourceWordID = sourceWord.WordID,
                            TargetWordID = targetWord.WordID
                        };
                        context.Translations.Add(newTranslation);
                        context.SaveChanges();

                        MessageBox.Show($"Слово '{newWordText}' (ID: {sourceWord.WordID}) успешно связано с переводом '{translateText}' (ID: {targetWord.WordID}). Добавлена 1 запись.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Эта пара слов уже существует в базе данных в указанном направлении.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                    }

                    tbWord.Clear();
                    tbTranslate.Clear();
                }
                catch (DbUpdateException ex)
                {
                    MessageBox.Show("Произошла ошибка при сохранении данных в базу. Проверьте правильность введенных данных.", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                catch (System.Exception ex)
                {
                    MessageBox.Show($"Произошла непредвиденная ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}

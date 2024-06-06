using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.Views;
using Plugin.Media.Abstractions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
using Xamarin.Forms.PancakeView;
using static System.Net.WebRequestMethods;

namespace Hobby_Hub.ViewModels
{
    public class SetProfileInfoViewModel : BaseViewModel
    {

        private string _name;
        public string Name
        {
            get => _name;
            set => SetProperty(ref _name, value);
        }

        private string _lastName;
        public string LastName
        {
            get => _lastName;
            set => SetProperty(ref _lastName, value);
        }

        private string _age;
        public string Age
        {
            get => _age;
            set => SetProperty(ref _age, value);
        }

        private string _gender;
        public string Gender
        {
            get => _gender;
            set => SetProperty(ref _gender, value);
        }

        private City _selectedCity;
        public City SelectedCity
        {
            get => _selectedCity;
            set => SetProperty(ref _selectedCity, value);
        }

        private string _bio;
        public string Bio
        {
            get => _bio;
            set => SetProperty(ref _bio, value);
        }

        private byte[] _photo;
        public byte[] Photo
        {
            get => _photo;
            set => SetProperty(ref _photo, value);
        }

        private ImageSource _previewPhoto;
        public ImageSource PreviewPhoto
        {
            get => _previewPhoto;
            set => SetProperty(ref _previewPhoto, value);
        }

        private ObservableCollection<Interest> _selectedInterests;
        public ObservableCollection<Interest> SelectedInterests
        {
            get => _selectedInterests;
            set => SetProperty(ref _selectedInterests, value);
        }

        private ObservableCollection<City> _cities;
        public ObservableCollection<City> Cities
        {
            get => _cities;
            set => SetProperty(ref _cities, value);
        }


        private string _maleGenderButtonBackgroundColor;
        public string MaleGenderButtonBackgroundColor
        {
            get => _maleGenderButtonBackgroundColor;
            set => SetProperty(ref _maleGenderButtonBackgroundColor, value);
        }

        private string _maleGenderButtonTextColor;
        public string MaleGenderButtonTextColor
        {
            get => _maleGenderButtonTextColor;
            set => SetProperty(ref _maleGenderButtonTextColor, value);
        }

        private string _femaleGenderButtonBackgroundColor;
        public string FemaleGenderButtonBackgroundColor
        {
            get => _femaleGenderButtonBackgroundColor;
            set => SetProperty(ref _femaleGenderButtonBackgroundColor, value);
        }

        private string _femaleGenderButtonTextColor;
        public string FemaleGenderButtonTextColor
        {
            get => _femaleGenderButtonTextColor;
            set => SetProperty(ref _femaleGenderButtonTextColor, value);
        }

        private bool _isInvalidData;
        public bool IsInvalidData
        {
            get => _isInvalidData;
            set => SetProperty(ref _isInvalidData, value);
        }

        private string _validationMessage;
        public string ValidationMessage
        {
            get => _validationMessage;
            set => SetProperty(ref _validationMessage, value);
        }

        public ICommand GoToPageCommand { get; }
        public ICommand SetMaleGenderCommand { get; }
        public ICommand SetFemaleGenderCommand { get; }
        public ICommand SetOrСhangePhotoCommand { get; }
        public ICommand DeletePhotoCommand { get; }
        public ICommand SelectInterestCommand { get; }
        public ICommand SelectCityCommand { get; }
        public SetProfileInfoViewModel()
        {
            MaleGenderButtonBackgroundColor = "White";
            MaleGenderButtonTextColor = "Black";
            FemaleGenderButtonBackgroundColor = "White";
            FemaleGenderButtonTextColor = "Black";

            GoToPageCommand = new Command<string>(async (page) => await GoToPage(page));
            SetMaleGenderCommand = new Command(SetMaleGender);
            SetFemaleGenderCommand = new Command(SetFemaleGender);
            SetOrСhangePhotoCommand = new Command(SetOrСhangePhoto);
            DeletePhotoCommand = new Command(DeletePhoto);
            SelectInterestCommand = new Command<string>(async (interestName) => await SelectInterest(interestName));
            SelectCityCommand = new Command<string>(async (cityName) => await SelectCity(cityName));
        }

        public async Task GoToPage(string page)
        {
            try
            {
                switch (page)
                {
                    case "SetNamePage1":
                        await Shell.Current.GoToAsync("SetNamePage");
                        break;

                    case "SetAgePage":
                        if (Name == null)
                        {
                            throw DataValidationException.NullName();
                        }
                        else
                        {
                            IsInvalidData = false;
                            await Shell.Current.GoToAsync("SetAgePage");
                        }
                        break;

                    case "SetGenderPage":
                        if (Age == null)
                        {
                            throw DataValidationException.NullAge();
                        }
                        else
                        {
                            IsInvalidData = false;
                            await Shell.Current.GoToAsync("SetGenderPage");
                        }
                        break;

                    case "SetCityPage":
                        if (Gender == null)
                        {
                            throw DataValidationException.NullGender();
                        }
                        else
                        {
                            IsInvalidData = false;
                            Cities = await CityContext.GetCitiesAsync();
                            await Shell.Current.GoToAsync("SetCityPage");
                        }
                        break;

                    case "SetBioPage":
                        if (SelectedCity == null)
                        {
                            throw DataValidationException.NullCity();
                        }
                        else
                        {
                            IsInvalidData = false;
                            await Shell.Current.GoToAsync("SetBioPage");
                        }
                        break;

                    case "SetPhotoPage":
                        await Shell.Current.GoToAsync("SetPhotoPage");
                        break;

                    case "SetInterestsPage":
                        SelectedInterests = new ObservableCollection<Interest>();
                        Categories = await CategoryContext.GetCategoriesAsync();
                        SearchText = null;

                        await Shell.Current.GoToAsync("SetInterestsPage");
                        break;

                    case "ProfilePage":
                        User currentUser = await CurrentUser.getInstance();
                        await currentUser.BindProfileToUser(await UserProfile.CreateUserProfile(currentUser.UserId, Name, int.Parse(Age), Gender, SelectedCity, Photo, SelectedInterests, lastName: LastName, bio: Bio));

                        await Shell.Current.GoToAsync("ProfilePage");
                        break;

                    default:
                        break;
                }
            }


            catch (DataValidationException ex)
            {
                ValidationMessage = ex.Message;
                IsInvalidData = true;
                await Task.Delay(2000);
                IsInvalidData = false;
            }
            catch (Exception ex)
            {
                ValidationMessage = "При вводе данных произошла непредвиденная ошибка: " + ex.Message;
                IsInvalidData = true;
            }
        }

        private void SetMaleGender()
        {
            MaleGenderButtonBackgroundColor = "Black";
            MaleGenderButtonTextColor = "White";

            FemaleGenderButtonBackgroundColor = "White";
            FemaleGenderButtonTextColor = "Black";

            Gender = "муж";
        }

        private void SetFemaleGender()
        {
            FemaleGenderButtonBackgroundColor = "Black";
            FemaleGenderButtonTextColor = "White";

            MaleGenderButtonBackgroundColor = "White";
            MaleGenderButtonTextColor = "Black";

            Gender = "жен";
        }

        private async void SetOrСhangePhoto()
        {
            FileResult photo = await MediaPicker.PickPhotoAsync();

            if (photo != null)
            {
                byte[] imageData;
                using (var stream = await photo.OpenReadAsync())
                {
                    using (var ms = new MemoryStream())
                    {
                        await stream.CopyToAsync(ms);
                        imageData = ms.ToArray();
                    }
                }
                Photo = imageData;
            }
            SetPhotoBytes(Photo);
        }

        public void SetPhotoBytes(byte[] imageData)
        {
            if (imageData != null && imageData.Length > 0)
            {
                // Преобразуем массив байтов в объект ImageSource
                PreviewPhoto = ImageSource.FromStream(() => new MemoryStream(imageData));
            }
            else
            {
                // Если массив байтов пустой или null, устанавливаем Photo в null
                PreviewPhoto = null;
            }
        }

        private void DeletePhoto()
        {
            Photo = null;
        }

        public async Task SelectInterest(string interestName)
        {

            Interest interest = await InterestContext.GetInterestByName(interestName);

            bool containsInterest = false;
            int selectedInterestIndex = -1;

            for (int i = 0; i < SelectedInterests.Count; i++)
            {
                if (SelectedInterests[i].InterestName == interestName)
                {
                    containsInterest = true;
                    selectedInterestIndex = i;
                    break;
                }
            }

            if (containsInterest)
            {
                SelectedInterests.RemoveAt(selectedInterestIndex);
                foreach (var category in Categories)
                {
                    foreach (var i in category.Interests)
                    {
                        if (i.InterestName == interestName)
                        {
                            i.ContainerBackgroundColor = Color.White;
                            i.ContainerTextColor = Color.Black;
                        }
                    }
                }
                IsInvalidData = false;
            }
            else
            {
                if (SelectedInterests.Count < 5)
                {
                    SelectedInterests.Add(interest);
                    foreach (var category in Categories)
                    {
                        foreach (var i in category.Interests)
                        {
                            if (i.InterestName == interestName)
                            {
                                i.ContainerBackgroundColor = Color.Black;
                                i.ContainerTextColor = Color.White;
                            }
                        }
                    }
                }
                else
                {
                    IsInvalidData = true;
                    ValidationMessage = "Нельзя выбрать больше пяти интересов\n";
                }
            }

        }

        public async Task SelectCity(string cityName)
        {
            // Получить город по имени
            City city = await CityContext.GetCityByName(cityName);

            // Если SelectedCity пуст, установить его на выбранный город
            if (SelectedCity == null)
            {
                SelectedCity = city;
                // Установить цвета для выбранного города
                foreach (var c in Cities)
                {
                    if (c.CityName == cityName)
                    {
                        c.ContainerBackgroundColor = Color.Black;
                        c.ContainerTextColor = Color.White;
                    }
                }
            }
            else
            {
                // Если выбран уже другой город
                if (SelectedCity.CityName != cityName)
                {
                    IsInvalidData = true;
                    ValidationMessage = "Нельзя выбрать 2 и более городов\n";
                }
                else // Если нажат на уже выбранный город еще раз, сбросить выбор
                {
                    SelectedCity = null;
                    // Восстановить цвета для всех городов
                    foreach (var c in Cities)
                    {
                        c.ContainerBackgroundColor = Color.White;
                        c.ContainerTextColor = Color.Black;
                    }
                }
            }
        }

        private ObservableCollection<Category> _categories;
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
        }

        private string _searchText;
        public string SearchText
        {
            get { return _searchText; }
            set
            {
                if (_searchText != value)
                {
                    _searchText = value;
                    OnPropertyChanged(nameof(SearchText));

                    Page currentPage = Shell.Current.CurrentPage;
                    if (currentPage is SetInterestsPage)
                    {
                        FilterInterests(_searchText);
                    }
                    else if (currentPage is SetCityPage)
                    {
                        FilterCities(_searchText);
                    }
                }
            }
        }
        public void FilterInterests(string searchText)
        {
            searchText = searchText.ToLower();

            // Если строка поиска пуста, установите видимость для всех категорий и интересов
            if (string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var category in Categories)
                {
                    category.IsVisible = true;
                    foreach (var interest in category.Interests)
                    {
                        interest.IsVisible = true;
                    }
                }
                return;
            }

            // Проходимся по каждой категории и интересам внутри нее
            foreach (var category in Categories)
            {
                bool categoryVisible = false; // Флаг для определения видимости категории

                foreach (var interest in category.Interests)
                {
                    // Фильтруем интересы в каждой категории
                    bool isVisible = interest.InterestName.ToLower().StartsWith(searchText);
                    interest.IsVisible = isVisible;

                    if (isVisible) // Если хотя бы один интерес видим, устанавливаем флаг видимости категории
                    {
                        categoryVisible = true;
                    }
                }

                // Устанавливаем видимость категории в зависимости от флага
                category.IsVisible = categoryVisible;
            }
        }

        public void FilterCities(string searchText)
        {
            searchText = searchText.ToLower();

            // Если строка поиска пуста, установите видимость для всех категорий и интересов
            if (string.IsNullOrWhiteSpace(searchText))
            {
                foreach (var city in Cities)
                {
                    city.IsVisible = true;
                }
                return;
            }

            foreach (var city in Cities)
            {
                city.IsVisible = city.CityName.ToLower().StartsWith(searchText);
            }
        }
    }
}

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

        private string _photo;
        public string Photo
        {
            get => _photo;
            set => SetProperty(ref _photo, value);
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

            InitializeCategories();

            InitializeCities();

            SelectedInterests = new ObservableCollection<Interest>();

        }
        private async void InitializeCategories()
        {
            Categories = await CategoryContext.GetCategoriesAsync();
        }
        private async void InitializeCities()
        {
            Cities = await CityContext.GetCitiesAsync();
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

                    case "SetBioPage":
                        if (Gender == null)
                        {
                            throw DataValidationException.NullGender();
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
                        //Categories = await CategoryContext.GetCategoriesAsync();

                        await Shell.Current.GoToAsync("SetInterestsPage");
                        break;

                    case "ProfilePage":
                        User currentUser = await CurrentUser.getInstance();
                        await currentUser.BindProfileToUser(await UserProfile.CreateUserProfile(currentUser.UserId, Name, int.Parse(Age), Gender, lastName: LastName, bio: Bio, image: Photo == null ? "https://cdn-icons-png.freepik.com/512/5987/5987424.png" : Photo));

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
                Photo = photo.FullPath;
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
            //City city = await CityContext.GetCityByName(cityName);

            //if (SelectedCity == null)
            //{
            //    SelectedCity = city;
            //    foreach(var c in Cities)
            //    {
            //        if(c.CityName == cityName)
            //        {
            //            c.ContainerBackgroundColor = Color.Black;
            //            c.ContainerTextColor = Color.White;
            //        }
            //    }
            //}
            //else
            //{
            //    foreach(var c in Cities)
            //    {
            //        if(SelectedCity.CityName == cityName)
            //        {
            //            SelectedCity = null;

            //            c.ContainerBackgroundColor = Color.White;
            //            c.ContainerTextColor = Color.Black;
            //            return;
            //        }
            //    }
            //    IsInvalidData = true;
            //    ValidationMessage = "Нельзя выбрать 2 и более городов\n";
            //}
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

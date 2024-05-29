using Hobby_Hub.Models;
using Hobby_Hub.Services;
using Hobby_Hub.Views;
using Plugin.Media.Abstractions;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using Xamarin.Essentials;
using Xamarin.Forms;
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

        private string _city;
        public string City
        {
            get => _city;
            set => SetProperty(ref _city, value);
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

        private ObservableCollection<Category> _categories;
        public ObservableCollection<Category> Categories
        {
            get => _categories;
            set => SetProperty(ref _categories, value);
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

            InitializeCategory();
        }
        private async void InitializeCategory()
        {
            Categories = await CategoryContext.GetCategoriesAsync();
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
                            await Shell.Current.GoToAsync("SetCityPage");
                        }
                        break;

                    case "SetBioPage":
                        //if (City == null)
                        //{
                        //    throw DataValidationException.NullCity();
                        //}
                        //else
                        //{
                            IsInvalidData = false;
                            await Shell.Current.GoToAsync("SetBioPage");
                        //}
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

    }
}

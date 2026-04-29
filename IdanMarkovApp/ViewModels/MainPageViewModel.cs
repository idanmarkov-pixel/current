using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Firebase.Auth;
using Firebase.Database.Streaming;
using IdanMarkovApp.Model;
using IdanMarkovApp.Service;
using IdanMarkovApp.Service.DBService;
using IdanMarkovApp.Service.DBService.Firebase;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IdanMarkovApp.ViewModels
{
	public partial class MainPageViewModel: ObservableObject
	{
		[ObservableProperty]
		private string _name;
		public MainPageViewModel() 
		{
			_name = "Hello " + (App.Current as App)!.CurrentUser!.FirstName!;
		}

		[RelayCommand]
		private async Task Settings()
		{
			await Shell.Current.GoToAsync("AccountView");
		}
	}
}

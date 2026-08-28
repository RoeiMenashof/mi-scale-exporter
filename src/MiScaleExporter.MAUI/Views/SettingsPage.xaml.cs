using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Autofac;
using MiScaleExporter.MAUI;
using MiScaleExporter.MAUI.ViewModels;

namespace MiScaleExporter.MAUI.Views
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class SettingPage : ContentPage
    {
        private ISettingsViewModel vm;
        public SettingPage()
        {
            InitializeComponent();
            this.BindingContext = vm = App.Container.Resolve<ISettingsViewModel>();
        }

        private void SexRadioSetToMale(object sender, EventArgs e)
        {
            vm.SexRadioSetToMale();
        }
        private void SexRadioSetToFemale(object sender, EventArgs e)
        {
            vm.SexRadioSetToFemale();
        }
        private void ScaleTypeSetToBodyCompositionScale(object sender, EventArgs e)
        {
            vm.ScaleTypeSetToBodyCompositionScale();
        }
        private void ScaleTypeSetToMiscale(object sender, EventArgs e)
        {
            vm.ScaleTypeSetToMiscale();
        }
        private void ScaleTypeSetToS400(object sender, EventArgs e)
        {
            vm.ScaleTypeSetToS400();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await vm.LoadPreferencesAsync();
        }
    }
}
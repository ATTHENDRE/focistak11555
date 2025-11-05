using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;

namespace FocistakApp
{
	public partial class MainWindow : Window
	{
		string fajlNev = "focistak.txt";
		bool valtozasTortent = false;

		public MainWindow()
		{
			InitializeComponent();
		}

		
		private void MenuMegnyitas_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				if (File.Exists(fajlNev))
				{
					lstFocistak.Items.Clear();
					foreach (var sor in File.ReadAllLines(fajlNev))
						lstFocistak.Items.Add(sor);
				}
				else
				{
					MessageBox.Show("A focistak.txt fájl nem található!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Error);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt a fájl beolvasása közben:\n" + ex.Message);
			}
		}

		
		private void BtnHozzaadas_Click(object sender, RoutedEventArgs e)
		{
			string uj = txtUjFocista.Text.Trim();
			if (!string.IsNullOrEmpty(uj))
			{
				lstFocistak.Items.Add(uj);
				txtUjFocista.Clear();
				valtozasTortent = true;
			}
			else
			{
				MessageBox.Show("Adj meg egy focista nevet!", "Figyelmeztetés", MessageBoxButton.OK, MessageBoxImage.Warning);
			}
		}

		
		private void MenuMentes_Click(object sender, RoutedEventArgs e)
		{
			try
			{
				var megerosites = MessageBox.Show("Biztosan menteni szeretnéd a változásokat?", "Megerősítés", MessageBoxButton.YesNo, MessageBoxImage.Question);
				if (megerosites == MessageBoxResult.Yes)
				{
					File.WriteAllLines(fajlNev, lstFocistak.Items.Cast<string>());
					MessageBox.Show("Mentés sikeres!", "Információ", MessageBoxButton.OK, MessageBoxImage.Information);
					valtozasTortent = false;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hiba történt a mentés során:\n" + ex.Message);
			}
		}

		
		private void MenuKilepes_Click(object sender, RoutedEventArgs e)
		{
			if (valtozasTortent)
			{
				var valasz = MessageBox.Show("Változások történtek, de még nem mentetted el. Biztosan kilépsz?", "Kilépés megerősítése", MessageBoxButton.YesNo, MessageBoxImage.Warning);
				if (valasz != MessageBoxResult.Yes)
					return;
			}

			Application.Current.Shutdown();
		}

		
		private void MenuNevjegy_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("⚽ Focisták App\n\nKészítette: Albert-Tóth Endre\n© 2025 Minden jog fenntartva.",
							"Névjegy", MessageBoxButton.OK, MessageBoxImage.Information);
		}
	}
}

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace SYCUserControl;

public class SearchableTextBox : Control
{
	private const string SEARCH_ICON_STRING = "F1 M 14.8076,31.1139L 20.0677,25.9957C 19.3886,24.8199 19.25,23.4554 19.25,22C 19.25,17.5817 22.5817,14 27,14C 31.4183,14 35,17.5817 35,22C 35,26.4183 31.4183,29.75 27,29.75C 25.6193,29.75 24.3204,29.6502 23.1868,29.0345L 17.8861,34.1924C 17.105,34.9734 15.5887,34.9734 14.8076,34.1924C 14.0266,33.4113 14.0266,31.895 14.8076,31.1139 Z M 27,17C 24.2386,17 22,19.2386 22,22C 22,24.7614 24.2386,27 27,27C 29.7614,27 32,24.7614 32,22C 32,19.2386 29.7614,17 27,17 Z";

	private TextBlock _ttbSearchTips;

	private TextBox _ttbInput;

	private Button _btnClear;

	private Popup _popup;

	private ListBox _lstSearchResult;

	private bool _canSearching = true;

	private Thread _searchThread;

	private object _showResultLock = new object();

	public static readonly DependencyProperty CornerRadiusProperty;

	public static readonly DependencyProperty IsShowSearchIconProperty;

	public static readonly DependencyProperty SearchIconForegroundProperty;

	public static readonly DependencyProperty SearchIconProperty;

	public static readonly DependencyProperty SearchIconHeightProperty;

	public static readonly DependencyProperty SearchIconWidthProperty;

	public static readonly DependencyProperty IsShowSearchTipsProperty;

	public static readonly DependencyProperty CanShowSearchTipsProperty;

	public static readonly DependencyProperty SearchTipsProperty;

	public static readonly DependencyProperty SearchTipsForegroundProperty;

	public static readonly DependencyProperty InputForegroundProperty;

	public static readonly DependencyProperty IsShowAllSearchResultProperty;

	public static readonly DependencyProperty MaxShownResultCountProperty;

	public static readonly DependencyProperty SearchItemsSourceProperty;

	public static readonly DependencyProperty SearchResultCollectionProperty;

	public static readonly DependencyProperty CanShowClearButtonProperty;

	public static readonly DependencyProperty SearchTextProperty;

	public static readonly DependencyProperty SelectedSearchItemProperty;

	public static readonly DependencyProperty IsShowRightSearchIconProperty;

	public static readonly DependencyProperty IsShowLeftSearchIconProperty;

	public static readonly DependencyProperty CaseSensitiveProperty;

	public static readonly RoutedEvent SelectedSearchItemChangedEvent;

	public Func<string, IList<SearchModel>, IList<SearchModel>> SearchMethod { get; set; }

	public bool CaseSensitive
	{
		get
		{
			return (bool)GetValue(CaseSensitiveProperty);
		}
		set
		{
			SetValue(CaseSensitiveProperty, value);
		}
	}

	public CornerRadius CornerRadius
	{
		get
		{
			return (CornerRadius)GetValue(CornerRadiusProperty);
		}
		set
		{
			SetValue(CornerRadiusProperty, value);
		}
	}

	public bool IsShowSearchIcon
	{
		get
		{
			return (bool)GetValue(IsShowSearchIconProperty);
		}
		set
		{
			SetValue(IsShowSearchIconProperty, value);
		}
	}

	public bool IsShowRightSearchIcon
	{
		get
		{
			return (bool)GetValue(IsShowRightSearchIconProperty);
		}
		set
		{
			SetValue(IsShowRightSearchIconProperty, value);
		}
	}

	public bool IsShowLeftSearchIcon
	{
		get
		{
			return (bool)GetValue(IsShowLeftSearchIconProperty);
		}
		set
		{
			SetValue(IsShowLeftSearchIconProperty, value);
		}
	}

	public Brush SearchIconForeground
	{
		get
		{
			return (Brush)GetValue(SearchIconForegroundProperty);
		}
		set
		{
			SetValue(SearchIconForegroundProperty, value);
		}
	}

	public Geometry SearchIcon
	{
		get
		{
			return (Geometry)GetValue(SearchIconProperty);
		}
		set
		{
			SetValue(SearchIconProperty, value);
		}
	}

	public double SearchIconHeight
	{
		get
		{
			return (double)GetValue(SearchIconHeightProperty);
		}
		set
		{
			SetValue(SearchIconHeightProperty, value);
		}
	}

	public double SearchIconWidth
	{
		get
		{
			return (double)GetValue(SearchIconWidthProperty);
		}
		set
		{
			SetValue(SearchIconWidthProperty, value);
		}
	}

	public bool IsShowSearchTips
	{
		get
		{
			return (bool)GetValue(IsShowSearchTipsProperty);
		}
		set
		{
			SetValue(IsShowSearchTipsProperty, value);
		}
	}

	public bool CanShowSearchTips
	{
		get
		{
			return (bool)GetValue(CanShowSearchTipsProperty);
		}
		set
		{
			SetValue(CanShowSearchTipsProperty, value);
		}
	}

	public string SearchTips
	{
		get
		{
			return (string)GetValue(SearchTipsProperty);
		}
		set
		{
			SetValue(SearchTipsProperty, value);
		}
	}

	public Brush SearchTipsForeground
	{
		get
		{
			return (Brush)GetValue(SearchTipsForegroundProperty);
		}
		set
		{
			SetValue(SearchTipsForegroundProperty, value);
		}
	}

	public Brush InputForeground
	{
		get
		{
			return (Brush)GetValue(InputForegroundProperty);
		}
		set
		{
			SetValue(InputForegroundProperty, value);
		}
	}

	public bool IsShowAllSearchResult
	{
		get
		{
			return (bool)GetValue(IsShowAllSearchResultProperty);
		}
		set
		{
			SetValue(IsShowAllSearchResultProperty, value);
		}
	}

	public int MaxShownResultCount
	{
		get
		{
			return (int)GetValue(MaxShownResultCountProperty);
		}
		set
		{
			SetValue(MaxShownResultCountProperty, value);
		}
	}

	public IList<SearchModel> SearchItemsSource
	{
		get
		{
			return (IList<SearchModel>)GetValue(SearchItemsSourceProperty);
		}
		set
		{
			SetValue(SearchItemsSourceProperty, value);
		}
	}

	public ObservableCollection<SearchModel> SearchResultCollection
	{
		get
		{
			return (ObservableCollection<SearchModel>)GetValue(SearchResultCollectionProperty);
		}
		set
		{
			SetValue(SearchResultCollectionProperty, value);
		}
	}

	public bool CanShowClearButton
	{
		get
		{
			return (bool)GetValue(CanShowClearButtonProperty);
		}
		set
		{
			SetValue(CanShowClearButtonProperty, value);
		}
	}

	public string SearchText
	{
		get
		{
			return (string)GetValue(SearchTextProperty);
		}
		set
		{
			SetValue(SearchTextProperty, value);
		}
	}

	public SearchModel SelectedSearchItem
	{
		get
		{
			return (SearchModel)GetValue(SelectedSearchItemProperty);
		}
		set
		{
			SetValue(SelectedSearchItemProperty, value);
		}
	}

	public event RoutedEventHandler SelectedSearchItemChanged
	{
		add
		{
			AddHandler(SelectedSearchItemChangedEvent, value);
		}
		remove
		{
			RemoveHandler(SelectedSearchItemChangedEvent, value);
		}
	}

	static SearchableTextBox()
	{
		CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(SearchableTextBox), new PropertyMetadata(new CornerRadius(0.0), null));
		IsShowSearchIconProperty = DependencyProperty.Register("IsShowSearchIcon", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true, null));
		SearchIconForegroundProperty = DependencyProperty.Register("SearchIconForeground", typeof(Brush), typeof(SearchableTextBox), new PropertyMetadata(new SolidColorBrush(Colors.Gray), null));
		SearchIconProperty = DependencyProperty.Register("SearchIcon", typeof(Geometry), typeof(SearchableTextBox), new PropertyMetadata(Geometry.Parse("F1 M 14.8076,31.1139L 20.0677,25.9957C 19.3886,24.8199 19.25,23.4554 19.25,22C 19.25,17.5817 22.5817,14 27,14C 31.4183,14 35,17.5817 35,22C 35,26.4183 31.4183,29.75 27,29.75C 25.6193,29.75 24.3204,29.6502 23.1868,29.0345L 17.8861,34.1924C 17.105,34.9734 15.5887,34.9734 14.8076,34.1924C 14.0266,33.4113 14.0266,31.895 14.8076,31.1139 Z M 27,17C 24.2386,17 22,19.2386 22,22C 22,24.7614 24.2386,27 27,27C 29.7614,27 32,24.7614 32,22C 32,19.2386 29.7614,17 27,17 Z"), null));
		SearchIconHeightProperty = DependencyProperty.Register("SearchIconHeight", typeof(double), typeof(SearchableTextBox), new PropertyMetadata(16.0, null));
		SearchIconWidthProperty = DependencyProperty.Register("SearchIconWidth", typeof(double), typeof(SearchableTextBox), new PropertyMetadata(16.0, null));
		IsShowSearchTipsProperty = DependencyProperty.Register("IsShowSearchTips", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true, null));
		CanShowSearchTipsProperty = DependencyProperty.Register("CanShowSearchTips", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true, null));
		SearchTipsProperty = DependencyProperty.Register("SearchTips", typeof(string), typeof(SearchableTextBox), new PropertyMetadata("请输入关键字搜索", null));
		SearchTipsForegroundProperty = DependencyProperty.Register("SearchTipsForeground", typeof(Brush), typeof(SearchableTextBox), new PropertyMetadata(new SolidColorBrush(Colors.Gray), null));
		InputForegroundProperty = DependencyProperty.Register("InputForeground", typeof(Brush), typeof(SearchableTextBox), new PropertyMetadata(new SolidColorBrush(Colors.Gray), null));
		IsShowAllSearchResultProperty = DependencyProperty.Register("IsShowAllSearchResult", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true, null));
		MaxShownResultCountProperty = DependencyProperty.Register("MaxShownResultCount", typeof(int), typeof(SearchableTextBox), new PropertyMetadata(10, null));
		SearchItemsSourceProperty = DependencyProperty.Register("SearchItemsSource", typeof(IList<SearchModel>), typeof(SearchableTextBox), new PropertyMetadata(null, null));
		SearchResultCollectionProperty = DependencyProperty.Register("SearchResultCollection", typeof(ObservableCollection<SearchModel>), typeof(SearchableTextBox), new PropertyMetadata(new ObservableCollection<SearchModel>(), null));
		CanShowClearButtonProperty = DependencyProperty.Register("CanShowClearButton", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true, OnCanShowClearButtonPropertyChanged));
		SearchTextProperty = DependencyProperty.Register("SearchText", typeof(string), typeof(SearchableTextBox), new PropertyMetadata("", OnSearchTextPropretyChanged));
		SelectedSearchItemProperty = DependencyProperty.Register("SelectedSearchItem", typeof(SearchModel), typeof(SearchableTextBox), new PropertyMetadata(null));
		IsShowRightSearchIconProperty = DependencyProperty.Register("IsShowRightSearchIcon", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true));
		IsShowLeftSearchIconProperty = DependencyProperty.Register("IsShowLeftSearchIcon", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(true));
		CaseSensitiveProperty = DependencyProperty.Register("CaseSensitive", typeof(bool), typeof(SearchableTextBox), new PropertyMetadata(false));
		SelectedSearchItemChangedEvent = EventManager.RegisterRoutedEvent("SelectedSearchItemChanged", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(SearchableTextBox));
		FrameworkElement.DefaultStyleKeyProperty.OverrideMetadata(typeof(SearchableTextBox), new FrameworkPropertyMetadata(typeof(SearchableTextBox)));
	}

	public override void OnApplyTemplate()
	{
		base.OnApplyTemplate();
		PreviewKeyDown += SearchableTextBox_PreviewKeyDown;
		_ttbSearchTips = GetTemplateChild("PART_TextBlockTips") as TextBlock;
		_ttbInput = GetTemplateChild("PART_TextBoxInput") as TextBox;
		if (_ttbInput != null)
		{
			_ttbInput.TextChanged += _ttbInput_TextChanged;
		}
		_popup = GetTemplateChild("PART_Popup") as Popup;
		_lstSearchResult = GetTemplateChild("PART_ListBoxSearchResult") as ListBox;
		if (_lstSearchResult != null)
		{
			_lstSearchResult.PreviewMouseLeftButtonUp += _lstSearchResult_PreviewMouseLeftButtonUp;
		}
		_btnClear = GetTemplateChild("PART_ButtonClear") as Button;
		if (_btnClear != null)
		{
			_btnClear.Click += _btnClear_Click;
		}
	}

	private static void OnCanShowClearButtonPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		if (d is SearchableTextBox { _btnClear: not null } stb)
		{
			if (!(bool)e.NewValue)
			{
				stb._btnClear.Visibility = Visibility.Collapsed;
			}
			else if (stb._ttbInput != null && !string.IsNullOrEmpty(stb._ttbInput.Text))
			{
				stb._btnClear.Visibility = Visibility.Visible;
			}
		}
	}

	private static void OnSearchTextPropretyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
	{
		SearchableTextBox stb = d as SearchableTextBox;
		if (stb == null || !stb._canSearching)
		{
			return;
		}
		string searchKey = e.NewValue as string;
		if (string.IsNullOrEmpty(searchKey))
		{
			if (stb._popup != null)
			{
				stb._popup.IsOpen = false;
			}
			return;
		}
		if (stb.SearchItemsSource == null || stb.SearchItemsSource.Count == 0)
		{
			if (stb._popup != null)
			{
				stb._popup.IsOpen = true;
			}
			if (stb._lstSearchResult != null)
			{
				stb._lstSearchResult.Visibility = Visibility.Collapsed;
			}
			return;
		}
		if (stb._searchThread != null && stb._searchThread.IsAlive)
		{
			try
			{
				stb._searchThread.Abort();
			}
			catch
			{
			}
		}
		List<SearchModel> searchSourcList = new List<SearchModel>();
		searchSourcList.AddRange(stb.SearchItemsSource);
		bool caseSensitive = stb.CaseSensitive;
		stb._searchThread = new Thread((object p) =>
		{
			IList<SearchModel> searchResultList = null;
			if (stb.SearchMethod != null)
			{
				searchResultList = stb.SearchMethod(searchKey, searchSourcList);
			}
			else if (caseSensitive)
			{
				searchResultList = stb.CaseSensitiveSearch(searchKey, searchSourcList);
			}
			else
			{
				searchResultList = stb.DefaultSearch(searchKey, searchSourcList);
			}
			stb.Dispatcher.Invoke(() =>
			{
				stb.ShowSearchResult(searchResultList);
			});
		});
		stb._searchThread.IsBackground = true;
		stb._searchThread.Start(searchKey);
	}

	private void _ttbInput_TextChanged(object sender, TextChangedEventArgs e)
	{
		if (string.IsNullOrEmpty(_ttbInput.Text))
		{
			if (CanShowSearchTips && _ttbSearchTips != null)
			{
				_ttbSearchTips.Visibility = Visibility;
			}
			if (CanShowClearButton && _btnClear != null)
			{
				_btnClear.Visibility = Visibility.Hidden;
			}
		}
		else
		{
			if (_ttbSearchTips != null)
			{
				_ttbSearchTips.Visibility = Visibility.Collapsed;
			}
			if (CanShowClearButton && _btnClear != null)
			{
				_btnClear.Visibility = Visibility.Visible;
			}
		}
	}

	private void _btnClear_Click(object sender, RoutedEventArgs e)
	{
		if (_ttbInput != null)
		{
			_ttbInput.Text = "";
		}
	}

	private void _lstSearchResult_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
	{
		ListBoxItem item = LVTreeHelper.GetAncestor<ListBoxItem>((DependencyObject)e.OriginalSource);
		if (item != null)
		{
			SetSelectedSearchItem(item.DataContext as SearchModel);
			_popup.IsOpen = false;
		}
	}

	private void SearchableTextBox_PreviewKeyDown(object sender, KeyEventArgs e)
	{
		if (_popup == null || !_popup.IsOpen || _lstSearchResult == null || _lstSearchResult.Items.Count == 0)
		{
			return;
		}
		if (e.Key == Key.Down && _lstSearchResult.SelectedIndex < _lstSearchResult.Items.Count - 1)
		{
			_lstSearchResult.SelectedIndex = ((_lstSearchResult.SelectedIndex != -1) ? (_lstSearchResult.SelectedIndex + 1) : 0);
			_lstSearchResult.ScrollIntoView(_lstSearchResult.SelectedItem);
		}
		if (e.Key == Key.Up)
		{
			if (_lstSearchResult.SelectedIndex == -1 || _lstSearchResult.SelectedIndex == 0)
			{
				_lstSearchResult.SelectedIndex = 0;
			}
			else
			{
				_lstSearchResult.SelectedIndex -= 1;
				_lstSearchResult.ScrollIntoView(_lstSearchResult.SelectedItem);
			}
		}
		if (e.Key == Key.Return)
		{
			if (_lstSearchResult.SelectedItem is SearchModel sm)
			{
				SetSelectedSearchItem(sm);
			}
			_popup.IsOpen = false;
		}
	}

	private List<SearchModel> DefaultSearch(string searchKey, IList<SearchModel> source)
	{
		List<SearchModel> searchResultList = new List<SearchModel>();
		if (string.IsNullOrEmpty(searchKey) || source == null || source.Count == 0)
		{
			return searchResultList;
		}
		foreach (SearchModel sm in source)
		{
			if (sm.SearchField.ToLower().Contains(searchKey.ToLower()))
			{
				searchResultList.Add(sm);
			}
		}
		return searchResultList;
	}

	private List<SearchModel> CaseSensitiveSearch(string searchKey, IList<SearchModel> source)
	{
		List<SearchModel> searchResultList = new List<SearchModel>();
		if (string.IsNullOrEmpty(searchKey) || source == null || source.Count == 0)
		{
			return searchResultList;
		}
		foreach (SearchModel sm in source)
		{
			if (sm.SearchField.Contains(searchKey))
			{
				searchResultList.Add(sm);
			}
		}
		return searchResultList;
	}

	private void SetSelectedSearchItem(SearchModel selectedSearchModel)
	{
		SelectedSearchItem = selectedSearchModel;
		RoutedEventArgs args = new RoutedEventArgs(SelectedSearchItemChangedEvent, this);
		RaiseEvent(args);
		if (selectedSearchModel != null)
		{
			_canSearching = false;
			SearchText = selectedSearchModel.Name;
			_canSearching = true;
		}
	}

	private void ShowSearchResult(IList<SearchModel> searchResultList)
	{
		lock (_showResultLock)
		{
			SearchResultCollection.Clear();
			if (searchResultList != null && searchResultList.Count > 0)
			{
				foreach (SearchModel sm in searchResultList)
				{
					SearchResultCollection.Add(sm);
				}
			}
			if (_popup != null)
			{
				_popup.IsOpen = true;
			}
			if (_lstSearchResult == null)
			{
				return;
			}
			if (SearchResultCollection.Count != 0)
			{
				_lstSearchResult.Visibility = Visibility.Visible;
				if (_lstSearchResult.GetItemsHost() is VirtualizingPanel virtualizingPanel)
				{
					virtualizingPanel.CallEnsureGenerator();
					virtualizingPanel.CallBringIndexIntoView(0);
				}
				ListBoxItem firstItem = (ListBoxItem)_lstSearchResult.ItemContainerGenerator.ContainerFromIndex(0);
				if (firstItem != null)
				{
					firstItem.UpdateLayout();
					firstItem.BringIntoView();
				}
			}
			else
			{
				_lstSearchResult.Visibility = Visibility.Collapsed;
			}
		}
	}
}

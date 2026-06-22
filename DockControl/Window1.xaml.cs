//
// Copyright (c) 2015, MindFusion LLC - Bulgaria.
//

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Threading;


namespace MindFusion.UI.Wpf.Samples.CS.DockControl
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : System.Windows.Window
    {
        public Window1()
        {
            InitializeComponent();

            properties.Content = GetContent("Properties");
            solutionExplorer.Content = GetContent("Solution Explorer");
            tabbedDocument.Content = GetContent("Tabbed Document");
            errorList.Content = GetContent("Error List");
            pendingCheckins.Content = GetContent("Pending Checkins");
            findSymbolResults.Content = GetContent("Find Symbol Results");
            toolbox.Content = GetContent("Toolbox");

            dockControl.ItemLoading += new EventHandler<ItemContentEventArgs>(OnItemLoading);
        }

        private void OnItemLoading(object sender, ItemContentEventArgs e)
        {
            if (e.Item.Content == null)
            {
                if (e.Item.Id == "TabbedDocument")
                    e.Item.Content = GetContent("Tabbed Document");
                if (e.Item.Id == "Properties")
                    e.Item.Content = GetContent("Properties");
                if (e.Item.Id == "SolutionExplorer")
                    e.Item.Content = GetContent("Solution Explorer");
                if (e.Item.Id == "Toolbox")
                    e.Item.Content = GetContent("Toolbox");
                if (e.Item.Id == "PendingCheckins")
                    e.Item.Content = GetContent("Pending Checkins");
                if (e.Item.Id == "ErrorList")
                    e.Item.Content = GetContent("Error List");
                if (e.Item.Id == "FindSymbolResults")
                    e.Item.Content = GetContent("Find Symbol Results");
            }
        }

        private List<Type> FilterPropertyGrid(PropertyGrid grid)
        {
            List<Type> list = new List<Type>();

            list.Add(typeof(Style));
            list.Add(typeof(CommandBindingCollection));
            list.Add(typeof(TriggerActionCollection));
            list.Add(typeof(TriggerCollection));
            list.Add(typeof(ControlTemplate));
            list.Add(typeof(DataTemplate));
            list.Add(typeof(ItemsPanelTemplate));
            list.Add(typeof(Transform));
            list.Add(typeof(XmlLanguage));
            list.Add(typeof(InputBinding));
            list.Add(typeof(InputBindingCollection));
            list.Add(typeof(GroupStyle));
            list.Add(typeof(ObservableCollection<GroupStyle>));
            list.Add(typeof(ResourceDictionary));
            list.Add(typeof(DependencyObjectType));
            list.Add(typeof(Dispatcher));
            list.Add(typeof(BindingGroup));
            list.Add(typeof(StyleSelector));
            list.Add(typeof(GroupStyleSelector));
            list.Add(typeof(DataTemplateSelector));
            list.Add(typeof(ContextMenu));
            list.Add(typeof(BitmapEffect));
            list.Add(typeof(BitmapEffectInput));
            list.Add(typeof(Cursor));
            list.Add(typeof(InputScope));
            list.Add(typeof(Effect));

            return list;
        }

        private TreeView CreateTreeView(bool hideScrollBar)
        {
            TreeView treeView = new TreeView();
            treeView.Padding = new Thickness(2);
            treeView.Margin = new Thickness(0, 0, 0, 0);
            treeView.BorderThickness = new Thickness(0);
            if (hideScrollBar)
            {
                treeView.Loaded += (ss, ee) =>
                {
                    TreeView tv = ss as TreeView;
                    ScrollViewer viewer = tv.Template.FindName("_tv_scrollviewer_", tv) as ScrollViewer;
                    if (viewer != null)
                    {
                        viewer.HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden;
                        viewer.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
                    }
                };
            }          

            return treeView;
        }

        private void AddTreeViewItem(ItemsControl itemsControl, string header, string isExpandable)
        {
            AddTreeViewItem(itemsControl, header, isExpandable, false);
        }

        private void AddTreeViewItem(ItemsControl itemsControl, string header, string isExpandable, bool withCheckBox)
        {
            StackPanel panel = new StackPanel() { Orientation = Orientation.Horizontal };

            if (withCheckBox)
            {
                Border border1 = new Border()
                {
                    Background = Brushes.White,
                    Margin = new Thickness(-1, 0, 0, 0),
                    Child = new CheckBox() { Margin = new Thickness(0, 0, 4, 0), VerticalAlignment = VerticalAlignment.Center, Padding = new Thickness(0) },
                };
                panel.Children.Add(border1);
            }


            Border border2 = new Border()
            {
                Background = Brushes.White,
                Margin = new Thickness(0, 0, 0, 0),
                Child = new Image() { Margin = new Thickness(-1, 1, 3, 1) },
            };
            panel.Children.Add(border2);

            if (isExpandable == "noIcon")
                panel.Children.Insert(0, new TextBlock() { Text = header, Margin = new Thickness(3, 0, 3, 0) });
            else
                panel.Children.Add(new TextBlock() { Text = header, Margin = new Thickness(3, 0, 3, 0) });
            TreeViewItem item = new TreeViewItem() { Tag = isExpandable, Header = panel, };
            item.Expanded += (s, e) => { SetTreeViewItemIcon(s); };
            item.Collapsed += (s, e) => { SetTreeViewItemIcon(s); };
            item.RequestBringIntoView += (s, e) => { e.Handled = true; };
            SetTreeViewItemIcon(item);
            itemsControl.Items.Add(item);
        }

        private void SetTreeViewItemIcon(object sender)
        {
            TreeViewItem item = sender as TreeViewItem;
            int index = (string)item.Tag == "noIcon"?1:(item.Header as StackPanel).Children.Count - 2;
            Image image = ((item.Header as StackPanel).Children[index] as Border).Child as Image;
            if ((string)item.Tag == "noIcon")
                image.Opacity = 0;

            if ((string)item.Tag == "isExpandable")
            {
                if (item.IsExpanded)
                    image.Source = bookopen;
                else
                    image.Source = bookclosed;
            }
            else 
            {
                image.Source = topic;
            }
            item.InvalidateMeasure();
            item.InvalidateArrange();
            item.UpdateLayout();
        }

        private ToolBar CreateToolBar()
        {
            ToolBar toolBar = new ToolBar();
            toolBar.Background = toolBarBackground;
            toolBar.Loaded += (s, e) =>
            {
                ToolBar tb = s as ToolBar;
                Grid overflowGrid = tb.Template.FindName("OverflowGrid", tb) as Grid;
                if (overflowGrid != null)
                    overflowGrid.Visibility = Visibility.Collapsed;

                Border mainPanelBorder = tb.Template.FindName("MainPanelBorder", tb) as Border;
                if (mainPanelBorder != null)
                {
                    mainPanelBorder.Margin = new Thickness();
                    mainPanelBorder.CornerRadius = new CornerRadius(0);
                    (mainPanelBorder.Parent as Grid).Margin = new Thickness(0);
                }
            };

            return toolBar;
        }

        private object GetContent(string contentType)
        {
            if (contentType == "Properties")
            {
                PropertyGrid pGrid = new PropertyGrid();
                pGrid.Background = new SolidColorBrush(Color.FromArgb(255, 188, 199, 216));
                pGrid.SectionBackground = null;
                pGrid.Name = "propertyGrid";
                pGrid.Header = "DockControl";
                pGrid.SectionMargin = new Thickness(0);
                pGrid.SelectedObject = dockControl;
                pGrid.PropertyDisplayType = PropertyDisplayType.DeclaredOnly;
                pGrid.ShowReadOnlyProperties = false;
                pGrid.FilterTypeList = FilterPropertyGrid(pGrid);
                return pGrid;
            }
            if (contentType == "Solution Explorer")
            {
                Grid grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(25) });
                grid.RowDefinitions.Add(new RowDefinition());


                ToolBar toolBar = CreateToolBar();
                toolBar.Items.Add(new Button() { Content = new Image() { Source = property }, ToolTip = "Properties (Alt + Enter)" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1});
                toolBar.Items.Add(new Button() { Content = new Image() { Source = copyHS }, ToolTip = "Show All Files" });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = saveHS }, ToolTip = "Refresh" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1});
                toolBar.Items.Add(new Button() { Content = new Image() { Source = printPreviewHS }, ToolTip = "View Class Diagram" });
                grid.Children.Add(toolBar);

                TreeView treeView = CreateTreeView(false);
                AddTreeViewItem(treeView, "Properties", "isExpandable");
                AddTreeViewItem(treeView, "References", "isExpandable");
                AddTreeViewItem(treeView, "Resources", "isExpandable");
                AddTreeViewItem(treeView, "App.xaml", "isExpandable");
                AddTreeViewItem(treeView, "Window1.xaml", "isExpandable");

                for (int i = 0; i < treeView.Items.Count; i++)
                {
                    TreeViewItem node = treeView.Items[i] as TreeViewItem;
                    if (i == 0)
                    {
                        AddTreeViewItem(node, "AssemblyInfo.cs", null);
                        AddTreeViewItem(node, "Resources.resx", "isExpandable");
                        AddTreeViewItem(node, "Settings.settings", "isExpandable");
                        for (int j = 1; j < node.Items.Count; j++)
                        {
                            TreeViewItem jNode = node.Items[j] as TreeViewItem;
                            if (j == 1)
                                AddTreeViewItem(jNode, "Resources.Designer.cs", null);
                            if (j == 2)
                                AddTreeViewItem(jNode, "Settings.Designer.cs", null);
                        }
                        node.IsExpanded = true;
                    }
                    if (i == 1)
                    {
                        AddTreeViewItem(node, "MindFusion.Common.Wpf", null);
                        AddTreeViewItem(node, "MindFusion.UI.Wpf", null);
                        AddTreeViewItem(node, "PresentationCore", null);
                        AddTreeViewItem(node, "PresentationFramework", null);
                        AddTreeViewItem(node, "System", null);
                        AddTreeViewItem(node, "System.Core", null);
                        AddTreeViewItem(node, "System.Data", null);
                        AddTreeViewItem(node, "System.Data.SetExtensions", null);
                        AddTreeViewItem(node, "System.Xml", null);
                        AddTreeViewItem(node, "System.Xml.Linq", null);
                        AddTreeViewItem(node, "WindowsBase", null);
                        node.IsExpanded = true;
                    }
                    if (i == 2)
                    {
                        AddTreeViewItem(node, "bookclosed.png", null);
                        AddTreeViewItem(node, "bookopen.png", null);
                        AddTreeViewItem(node, "topic.png", null);
                    }
                    if (i == 3)
                    {
                        AddTreeViewItem(node, "App.xaml.cs", null);

                    }
                    if (i == 4)
                    {
                        AddTreeViewItem(node, "Window1.xaml.cs", null);
                    }
                }
                Grid.SetRow(treeView, 1);
                grid.Children.Add(treeView);

                return grid;
            }
            if (contentType == "Tabbed Document")
            {
                Grid grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(100) });
                grid.RowDefinitions.Add(new RowDefinition());
                grid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(3,GridUnitType.Star)});
                //grid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                Border border = new Border();
                border.Background = new SolidColorBrush(Color.FromArgb(255, 240, 241, 243));
                Grid.SetColumnSpan(border, 2);
                Grid.SetRowSpan(border, 2);
                grid.Children.Add(border);

                //Background
                Image image = new Image()
                {
                    Source = backImage,    
                    Stretch = Stretch.Fill,
                };
                Border imageBorder = new Border()
                {
                    Child = image,
                    Height = 100,
                };
                StackPanel panel = new StackPanel();
                panel.Children.Add(imageBorder);
                Grid.SetColumnSpan(panel, 2);
                grid.Children.Add(panel);

               


                TextBlock title = new TextBlock();
                title.FontSize = 18;
                title.Text = "DockControl Sample";
                
                title.Margin = new Thickness(15, 10, 15, 10);
                title.VerticalAlignment = VerticalAlignment.Bottom;
                grid.Children.Add(title);

                TextBlock label = new TextBlock();
                label.Text = "This sample illustrates the docking component. Various windows are initially docked to the sides of the container. The windows can be docked and undocked interactively by clicking on their headers with the mouse and dragging.";
                label.TextWrapping = TextWrapping.Wrap;
                label.Margin = new Thickness(15, 10, 15, 10);
                Grid.SetRow(label, 1);
                grid.Children.Add(label);


                return grid;
            }
            if (contentType == "Error List")
            {
                Grid grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(25) });
                grid.RowDefinitions.Add(new RowDefinition());

                ToolBar toolBar = CreateToolBar();

                Button button1 = new Button();
                StackPanel panel1 = new StackPanel() { Orientation = Orientation.Horizontal };
                panel1.Children.Add(new Image() { Source = saveHS });
                panel1.Children.Add(new TextBlock() { Margin = new Thickness(4, 0, 0, 0), Text = "0 Errors" });
                button1.Content = panel1;
                toolBar.Items.Add(button1);

                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });

                Button button2 = new Button();
                StackPanel panel2 = new StackPanel() { Orientation = Orientation.Horizontal };
                panel2.Children.Add(new Image() { Source = saveHS });
                panel2.Children.Add(new TextBlock() { Margin = new Thickness(4, 0, 0, 0), Text = "0 Warnings" });
                button2.Content = panel2;
                toolBar.Items.Add(button2);

                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });

                Button button3 = new Button();
                StackPanel panel3 = new StackPanel() { Orientation = Orientation.Horizontal };
                panel3.Children.Add(new Image() { Source = saveHS });
                panel3.Children.Add(new TextBlock() { Margin = new Thickness(4, 0, 0, 0), Text = "0 Messages" });
                button3.Content = panel3;
                toolBar.Items.Add(button3);

                grid.Children.Add(toolBar);


                GridView gridView = new GridView();
                for (int i = 0; i < 5; i++)
                {
                    string s = "";
                    if (i == 0)
                        s = "Description";
                    if (i == 1)
                        s = "File";
                    if (i == 2)
                        s = "Line";
                    if (i == 3)
                        s = "Column";
                    if (i == 4)
                        s = "Project";

                    GridViewColumn gvc = new GridViewColumn() { Header = s, DisplayMemberBinding = new Binding(s) };           
                    gridView.Columns.Add(gvc);
                }


                ListView view = new ListView() { BorderThickness = new Thickness(0) };


                GridViewItem item1 = new GridViewItem();
                item1.Description = "Argument missing";
                item1.File = "Window1.xaml.cs";
                item1.Line = "147";
                item1.Column = "41";
                item1.Project = "DockControl";
                view.Items.Add(item1);

                GridViewItem item2 = new GridViewItem();
                item2.Description = "Argument missing";
                item2.File = "Window1.xaml.cs";
                item2.Line = "127";
                item2.Column = "31";
                item2.Project = "DockControl";
                view.Items.Add(item2);
                
                GridViewItem item3 = new GridViewItem();
                item3.Description = "The name 'x' does not exist in the current context";
                item3.File = "Window1.xaml.cs";
                item3.Line = "134";
                item3.Column = "37";
                item3.Project = "DockControl";
                view.Items.Add(item3);


                view.View = gridView;
                Grid.SetRow(view, 1);
                grid.Children.Add(view);

                return grid;

            }
            if (contentType == "Pending Checkins")
            {
                Grid grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(25) });
                grid.RowDefinitions.Add(new RowDefinition());


                ToolBar toolBar = CreateToolBar();

                //Item1
                Button button1 = new Button();
                StackPanel panel1 = new StackPanel() { Orientation = Orientation.Horizontal };
                panel1.Children.Add(new Image() { Source = pasteHS, ToolTip = "Check In" });
                panel1.Children.Add(new TextBlock() { Margin = new Thickness(4, 0, 0, 0), Text = "Check In", ToolTip = "Check In" });
                button1.Content = panel1;
                toolBar.Items.Add(button1);

                //Item2
                Button button2 = new Button();
                StackPanel panel2 = new StackPanel() { Orientation = Orientation.Horizontal };
                panel2.Children.Add(new Image() { Source = commentHS, ToolTip = "Comments" });
                panel2.Children.Add(new TextBlock() { Margin = new Thickness(4, 0, 0, 0), Text = "Comments", ToolTip = "Comments" });
                button2.Content = panel2;
                toolBar.Items.Add(button2);

                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = documentHS }, ToolTip = "Options" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = sortHS }, ToolTip = "Sort" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = property }, ToolTip = "Column" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = copyHS }, ToolTip = "Tree View" });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = saveHS }, ToolTip = "Flat View" });


                grid.Children.Add(toolBar);


                Grid innerGrid = new Grid();
                innerGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(300) });
                innerGrid.ColumnDefinitions.Add(new ColumnDefinition());
                innerGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(20) });
                innerGrid.RowDefinitions.Add(new RowDefinition());
                Grid.SetRow(innerGrid, 2);
                grid.Children.Add(innerGrid);



                for (int i = 0; i < 2; i++)
                {
                    TextBlock block = new TextBlock();
                    block.Margin = new Thickness(4, 0, 0, 0);

                    Border inBorder = new Border()
                    {
                        BorderThickness = new Thickness(1, 1, 0, 0),
                        BorderBrush = Brushes.White,
                        Background = new SolidColorBrush(Color.FromArgb(255, 240, 240, 240)),
                        Child = block,
                    };
                    Border outBorder = new Border()
                    {
                        BorderThickness = new Thickness(0, 1, 1, 1),
                        BorderBrush = new SolidColorBrush(Color.FromArgb(255, 160, 160, 160)),
                        Child = inBorder,
                    };
                    if (i == 0)
                    {
                        block.Text = "Name";
                    }
                    else
                    {
                        block.Text = "Change type";
                        Grid.SetColumn(outBorder, 1);
                    }
                    innerGrid.Children.Add(outBorder);
                }


                TreeView treeView = CreateTreeView(true);               
                AddTreeViewItem(treeView, "Items below solution 'MindFusion.UI.Wpf.2010'", "isExpandable", true);
                for (int i = 0; i < treeView.Items.Count; i++)
                {
                    TreeViewItem node = treeView.Items[i] as TreeViewItem;
                    node.IsExpanded = true;
                    AddTreeViewItem(node, "Files below 'MindFusion.UI.Wpf.2010'", "isExpandable", true);
                    for (int j = 0; j < node.Items.Count; j++)
                    {
                        TreeViewItem jNode = node.Items[j] as TreeViewItem;
                        jNode.IsExpanded = true;
                        AddTreeViewItem(jNode, "MindFusion.UI.Wpf", "isExpandable", true);
                        for (int k = 0; k < jNode.Items.Count; k++)
                        {
                            TreeViewItem kNode = jNode.Items[k] as TreeViewItem;
                            kNode.IsExpanded = true;
                            AddTreeViewItem(kNode, "ButtonElement.cs", null, true);
                            AddTreeViewItem(kNode, "Dock.cs", null, true);
                            AddTreeViewItem(kNode, "DockEventArgs.cs", null, true);
                            AddTreeViewItem(kNode, "DockItem.cs", null, true);
                            AddTreeViewItem(kNode, "DockItemState.cs", null, true);
                            AddTreeViewItem(kNode, "DockLocation.cs", null, true);
                            AddTreeViewItem(kNode, "DockVisibilityConverter.cs", null, true);
                            AddTreeViewItem(kNode, "PropertyGrid.cs", null, true);                          
                        }
                    }
                }
                Grid.SetRow(treeView, 1);
                innerGrid.Children.Add(treeView);



                TreeView treeView2 = CreateTreeView(true);
                AddTreeViewItem(treeView2, "", "noIcon");
                AddTreeViewItem(treeView2, "", "noIcon");
                AddTreeViewItem(treeView2, "", "noIcon");
                for (int i = 0; i < 8; i++)
                    AddTreeViewItem(treeView2, "Content", "noIcon");               
                Grid.SetRow(treeView2, 1);
                Grid.SetColumn(treeView2, 1);
                innerGrid.Children.Add(treeView2);
               


                GridSplitter spliter = new GridSplitter();
                spliter.VerticalAlignment = VerticalAlignment.Stretch;
                spliter.HorizontalAlignment = HorizontalAlignment.Right;
                spliter.Width = 5;
                spliter.Background = Brushes.Transparent;
                spliter.Margin = new Thickness(0, 0, -2, 0);
                spliter.ShowsPreview = true;
                Grid.SetRowSpan(spliter, 5);
                innerGrid.Children.Add(spliter);

                return grid;
            }
            if (contentType == "Toolbox")
            {
                Grid grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(25) });
                grid.RowDefinitions.Add(new RowDefinition());


                ToolBar toolBar = CreateToolBar();
                toolBar.Items.Add(new Button() { Content = new Image() { Source = saveHS }, ToolTip = "Save" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = copyHS }, ToolTip = "Copy" });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = pasteHS }, ToolTip = "Paste" });
                grid.Children.Add(toolBar);

                TextBlock label = new TextBlock();
                label.Margin = new Thickness(15,10,15,10);
                label.TextWrapping = TextWrapping.Wrap;
                label.Text = "There are no usable controls in this group.Drag an item into this text to add it to the toolbox.";
                Grid.SetRow(label, 1);
                grid.Children.Add(label);

                return grid;
            }
            if (contentType == "Find Symbol Results")
            {
                Grid grid = new Grid();
                grid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(25) });
                grid.RowDefinitions.Add(new RowDefinition());


                ToolBar toolBar = CreateToolBar();
                toolBar.Items.Add(new Button() { Content = new Image() { Source = saveHS }, ToolTip = "Save" });
                toolBar.Items.Add(new Separator() { Background = toolBarSeparateBrush, Width = 1 });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = copyHS }, ToolTip = "Copy" });
                toolBar.Items.Add(new Button() { Content = new Image() { Source = pasteHS }, ToolTip = "Paste" });
                grid.Children.Add(toolBar);

                TextBlock label = new TextBlock();
                label.Margin = new Thickness(15, 10, 15, 10);
                label.TextWrapping = TextWrapping.Wrap;
                label.Text = "<Empty Content>";
                Grid.SetRow(label, 1);
                grid.Children.Add(label);

                return grid;
            }

            return null;
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            MenuItem clickItem = sender as MenuItem;
            if (clickItem.Name == "save")
            {
                dockControl.SaveToXml("SaveXml");
            }
            else if (clickItem.Name == "load")
            {
				if (System.IO.File.Exists("SaveXml"))
					dockControl.LoadFromXml("SaveXml");
            }
            else if (clickItem.Name == "close")
            {
                Application.Current.MainWindow.Close();
            }
            else
            {
                if (clickItem.Name == "tabbedDocumentMenuItem")
                {
                    if (!IsItemVisible("TabbedDocument"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "tabbedDocument",
                            Header = "Tabbed Document",
                            Id = "TabbedDocument",
                            Icon = documentHS,
                            Content = GetContent("Tabbed Document"),
                        };
                        TabbedDocument tabDoc = new TabbedDocument();
                        tabDoc.Items.Add(item);
                        dockControl.Items.Add(tabDoc);
                    }
                }
                if (clickItem.Name == "propertiesMenuItem")
                {
                    if (!IsItemVisible("Properties"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "properties",
                            Header = "Properties",
                            Id = "Properties",
                            Icon = property,
                            Content = GetContent("Properties"),
                        };
                        DockWindow window = new DockWindow();
                        window.Items.Add(item);
                        dockControl.Items.Add(window);
                    }
                }
                if (clickItem.Name == "solutionExplorerMenuItem")
                {
                    if (!IsItemVisible("SolutionExplorer"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "solutionExplorer",
                            Header = "Solution Explorer",
                            Id = "SolutionExplorer",
                            Icon = property,
                            Content = GetContent("Solution Explorer"),
                        };
                        DockWindow window = new DockWindow();
                        window.Items.Add(item);
                        dockControl.Items.Add(window);
                    }
                }
                if (clickItem.Name == "toolboxMenuItem")
                {
                    if (!IsItemVisible("Toolbox"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "toolbox",
                            Header = "Toolbox",
                            Id = "Toolbox",
                            Icon = property,
                            Content = GetContent("Toolbox"),
                        };
                        DockWindow window = new DockWindow();
                        window.Items.Add(item);
                        dockControl.Items.Add(window);
                    }
                }
                if (clickItem.Name == "pendingCheckinsMenuItem")
                {
                    if (!IsItemVisible("PendingCheckins"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "pendingCheckins",
                            Header = "Pending Checkins",
                            Id = "PendingCheckins",
                            Icon = property,
                            Content = GetContent("Pending Checkins"),
                        };
                        DockWindow window = new DockWindow();
                        window.Items.Add(item);
                        dockControl.Items.Add(window);
                    }
                }
                if (clickItem.Name == "errorListMenuItem")
                {
                    if (!IsItemVisible("ErrorList"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "errorList",
                            Header = "Error List",
                            Id = "ErrorList",
                            Icon = property,
                            Content = GetContent("Error List"),
                        };
                        DockWindow window = new DockWindow();
                        window.Items.Add(item);
                        dockControl.Items.Add(window);
                    }
                }
                if (clickItem.Name == "findSymbolResultsMenuItem")
                {
                    if (!IsItemVisible("FindSymbolResults"))
                    {
                        DockItem item = new DockItem()
                        {
                            Name = "findSymbolResults",
                            Header = "Find Symbol Results",
                            Id = "FindSymbolResults",
                            Icon = property,
                            Content = GetContent("Find Symbol Results"),
                        };
                        DockWindow window = new DockWindow();
                        window.Items.Add(item);
                        dockControl.Items.Add(window);
                    }
                }
            }
        }

        private bool IsItemVisible(string id)
        {
            List<DockItem> list = new List<DockItem>();
            dockControl.GetAllDockItems(list);
            foreach (DockItem item in list)
            {
                if (item.Id == id)
                    return true;
            }
            return false;
        }

      

        private Brush toolBarSeparateBrush = new SolidColorBrush(Color.FromArgb(255, 133, 145, 162));
        private Brush toolBarBackground = new SolidColorBrush(Color.FromArgb(255, 188, 199, 216));

        private BitmapImage openHS = new BitmapImage(new Uri("/Resources/openHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage saveHS = new BitmapImage(new Uri("/Resources/saveHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage cutHS = new BitmapImage(new Uri("/Resources/CutHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage copyHS = new BitmapImage(new Uri("/Resources/CopyHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage pasteHS = new BitmapImage(new Uri("/Resources/PasteHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage deleteHS = new BitmapImage(new Uri("/Resources/DeleteHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage printPreviewHS = new BitmapImage(new Uri("/Resources/PrintPreviewHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage mergeHS = new BitmapImage(new Uri("/Resources/MergeHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage help = new BitmapImage(new Uri("/Resources/Help.png", UriKind.RelativeOrAbsolute));
        private BitmapImage property = new BitmapImage(new Uri("/Resources/property.png", UriKind.RelativeOrAbsolute));
        private BitmapImage logo = new BitmapImage(new Uri("/Resources/logo.png", UriKind.RelativeOrAbsolute));
        private BitmapImage bookopen = new BitmapImage(new Uri("/Resources/bookopen.png", UriKind.RelativeOrAbsolute));
        private BitmapImage bookclosed = new BitmapImage(new Uri("/Resources/bookclosed.png", UriKind.RelativeOrAbsolute));
        private BitmapImage topic = new BitmapImage(new Uri("/Resources/topic.png", UriKind.RelativeOrAbsolute));
        private BitmapImage backImage = new BitmapImage(new Uri("/Resources/backImage.png", UriKind.RelativeOrAbsolute));
        private BitmapImage commentHS = new BitmapImage(new Uri("/Resources/CommentHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage documentHS = new BitmapImage(new Uri("/Resources/DocumentHS.png", UriKind.RelativeOrAbsolute));
        private BitmapImage sortHS = new BitmapImage(new Uri("/Resources/SortHS.png", UriKind.RelativeOrAbsolute));
    }

    public class GridViewItem
    {
        public string Description { get; set; }
        public string File { get; set; }
        public string Line { get; set; }
        public string Column { get; set; }
        public string Project { get; set; }
    }
}

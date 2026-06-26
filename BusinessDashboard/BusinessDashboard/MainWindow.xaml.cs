using MindFusion.Diagramming.Wpf;
using MindFusion.Diagramming.Wpf;
using MindFusion.Mapping;
using MindFusion.Mapping.Wpf;
using MindFusion.Scheduling;
using MindFusion.Scheduling.Wpf;
using System.IO;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BusinessDashboard
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private List<FileInfo> mapFiles;
        private int mapIndex;

        public MainWindow()
        {
            InitializeComponent();
            this.Loaded += MainWindow_Loaded;
            dockControl.ItemLoading += DockControl_ItemLoading;

            MindFusion.Licensing.LicenseManager.AddLicense("license-key-here");
           
        }

        private void DockControl_ItemLoading(object? sender, MindFusion.UI.Wpf.ItemContentEventArgs e)
        {
            if (e.Item.Content == null)
            {
                if (e.Item.Id == "SpreadsheetDocument")
                    e.Item.Content = financialSheet;
                else if (e.Item.Id == "DiagramDocument")
                    e.Item.Content = workflowDiagram;
                else if (e.Item.Id == "ScheduleDocument")
                    e.Item.Content = teamCalendar;
                else if (e.Item.Id == "MapDocument")
                    e.Item.Content = coverageMap;
            }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeSpreadsheet();
            InitializeDiagram();
            InitializeMap();
            InitializeCalendar();
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            string layoutPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "mindfusion_layout.xml");

            if (sender == save)
            {
                try
                {
                    dockControl.SaveToXml(layoutPath);
                    MessageBox.Show($"Layout successfully saved to My Documents!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error saving layout: {ex.Message}");
                }
            }
            if (sender == load)
            {
                try
                {
                    if (File.Exists(layoutPath))
                    {
                        dockControl.LoadFromXml(layoutPath);
                        MessageBox.Show($"Layout successfully loaded!");
                    }
                    else
                    {
                        MessageBox.Show($"No saved layout found. Save a layout first!");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading layout: {ex.Message}");
                }
            }
            if (sender == close)
            {
                Close();
            }
        }

        private void InitializeCalendar()
        {
            try
            {
                // Switch view to SingleMonth for a clean, comprehensive monthly view
                teamCalendar.CurrentView = MindFusion.Scheduling.Wpf.CalendarView.SingleMonth;

                // Dynamically fetch current year and month, and center the month view
                int year = DateTime.Today.Year;
                int month = DateTime.Today.Month;
                teamCalendar.Date = new DateTime(year, month, 1);

                // 1. Multi-Day International Tech Conference (Banner Appointment: Days 10 - 13)
                var app1 = new Appointment
                {
                    StartTime = new DateTime(year, month, 10, 9, 0, 0),
                    EndTime = new DateTime(year, month, 13, 18, 0, 0),
                    HeaderText = "International Tech Conference",
                    DescriptionText = "Showcasing MindFusion's WPF Pack modernizations."
                };
                teamCalendar.Schedule.Items.Add(app1);

                CalendarStyle style1 = new CalendarStyle();
                style1.Background = Brushes.LightBlue; // LightBlue matching "Receive Lead" shape!
                teamCalendar.SetItemStyle(app1, style1);

                // 2. Corporate Board Meeting (Today: Day 4)
                var app2 = new Appointment
                {
                    StartTime = new DateTime(year, month, 4, 10, 0, 0),
                    EndTime = new DateTime(year, month, 4, 12, 0, 0),
                    HeaderText = "Corporate Board Meeting",
                    DescriptionText = "Reviewing executive dashboard success and Q3 forecasts."
                };
                teamCalendar.Schedule.Items.Add(app2);

                CalendarStyle style2 = new CalendarStyle();
                style2.Background = Brushes.Plum;
                teamCalendar.SetItemStyle(app2, style2);

                // 3. Business Trip to Buenos Aires (Next Week: Days 17 - 21)
                var app3 = new Appointment
                {
                    StartTime = new DateTime(year, month, 16, 9, 0, 0),
                    EndTime = new DateTime(year, month, 23, 17, 0, 0),
                    HeaderText = "Business Trip - Buenos Aires HQ",
                    DescriptionText = "Deploying GIS Mapping Coverage dashboards."
                };
                teamCalendar.Schedule.Items.Add(app3);

                CalendarStyle style3 = new CalendarStyle();
                style3.Background = Brushes.LightCoral; // LightCoral matching "Archive Lead" shape!
                teamCalendar.SetItemStyle(app3, style3);

                // 4. Product Launch Review (Tomorrow: Day 25)
                var app4 = new Appointment
                {
                    StartTime = new DateTime(year, month, 25, 14, 0, 0),
                    EndTime = new DateTime(year, month, 25, 15, 30, 0),
                    HeaderText = "Product Launch Review",
                    DescriptionText = "Final check on virtual keyboard & spreadsheet controls."
                };
                teamCalendar.Schedule.Items.Add(app4);

                CalendarStyle style4 = new CalendarStyle();
                style4.Background = Brushes.LightGreen;
                teamCalendar.SetItemStyle(app4, style4);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Calendar Error: {ex.Message}");
            }
        }


        private void InitializeDiagram()
        {
            try
            {
                var diagram = workflowDiagram.Diagram;
                diagram.ClearAll();
                workflowDiagram.Behavior = MindFusion.Diagramming.Wpf.Behavior.Modify;

                // 1. Create nodes in a branched vertical structure
                // Node 1: Start Process (Top)
                var node1 = diagram.Factory.CreateShapeNode(90, 20, 110, 40);
                node1.Text = "Receive Lead";
                node1.Brush = Brushes.LightBlue;

                // Node 2: Decision Diamond (Center)
                var node2 = diagram.Factory.CreateShapeNode(90, 100, 110, 45);
                node2.Shape = MindFusion.Diagramming.Wpf.Shape.FromId("Decision");
                node2.Text = "Qualified?";
                node2.Brush = Brushes.LightYellow;

                // Node 3: Yes Branch (Bottom Left)
                var node3 = diagram.Factory.CreateShapeNode(20, 190, 110, 40);
                node3.Text = "Develop Proposal";
                node3.Brush = Brushes.LightGreen;

                // Node 4: No Branch (Bottom Right)
                var node4 = diagram.Factory.CreateShapeNode(160, 190, 110, 40);
                node4.Text = "Archive Lead";
                node4.Brush = Brushes.LightCoral;

                // 2. Link them with styled text labels & coordinated lila arrowheads
                var link1 = diagram.Factory.CreateDiagramLink(node1, node2);
                link1.HeadBrush = Brushes.Plum; // Lila/Plum matching map & calendar!
                link1.HeadShape = MindFusion.Diagramming.Wpf.Shape.FromId("Triangle");

                var linkYes = diagram.Factory.CreateDiagramLink(node2, node3);
                linkYes.Text = "Yes";
                linkYes.TextBrush = Brushes.Green;
                linkYes.HeadBrush = Brushes.Plum; // Lila/Plum matching map & calendar!
                linkYes.HeadShape = MindFusion.Diagramming.Wpf.Shape.FromId("Triangle");

                var linkNo = diagram.Factory.CreateDiagramLink(node2, node4);
                linkNo.Text = "No";
                linkNo.TextBrush = Brushes.Red;
                linkNo.HeadBrush = Brushes.Plum; // Lila/Plum matching map & calendar!
                linkNo.HeadShape = MindFusion.Diagramming.Wpf.Shape.FromId("Triangle");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Diagram Error: {ex.Message}");
            }
        }


        private void InitializeSpreadsheet()
        {
            try
            {
                var workbook = financialSheet.Workbook;
                var sheet = workbook.Worksheets.Add();
                sheet.Name = "Q3 Sales Forecast";
                sheet.Columns[0].Width = 160;
                sheet.Columns[1].Width = 100;
                sheet.Columns[2].Width = 100;
                sheet.Columns[3].Width = 100;
                sheet.Columns[4].Width = 120;

                // Headers
                sheet.Cells[0, 0].Data = "Department";
                sheet.Cells[1, 0].Data = "July";
                sheet.Cells[2, 0].Data = "August";
                sheet.Cells[3, 0].Data = "September";
                sheet.Cells[4, 0].Data = "Quarter Total";

                // Format Headers with Bold and a professional light-gray pastel background
                var headerGray = new SolidColorBrush(Color.FromRgb(240, 242, 245));
                for (int col = 0; col <= 4; col++)
                {
                    sheet.Cells[col, 0].Style.FontBold = true;
                    sheet.Cells[col, 0].Style.Background = headerGray;
                }

                // Data Rows
                sheet.Cells[0, 1].Data = "Enterprise Software";
                sheet.Cells[1, 1].Data = 45000;
                sheet.Cells[2, 1].Data = 48500;
                sheet.Cells[3, 1].Data = 52000;
                sheet.Cells[4, 1].Data = "=SUM(B2:D2)";

                sheet.Cells[0, 2].Data = "Cloud Subscriptions";
                sheet.Cells[1, 2].Data = 28000;
                sheet.Cells[2, 2].Data = 31000;
                sheet.Cells[3, 2].Data = 34500;
                sheet.Cells[4, 2].Data = "=SUM(B3:D3)";

                sheet.Cells[0, 3].Data = "Professional Services";
                sheet.Cells[1, 3].Data = 15000;
                sheet.Cells[2, 3].Data = 16500;
                sheet.Cells[3, 3].Data = 18000;
                sheet.Cells[4, 3].Data = "=SUM(B4:D4)";

                // Total Row
                sheet.Cells[0, 4].Data = "Total Revenue";
                sheet.Cells[1, 4].Data = "=SUM(B2:B4)";
                sheet.Cells[2, 4].Data = "=SUM(C2:C4)";
                sheet.Cells[3, 4].Data = "=SUM(D2:D4)";
                sheet.Cells[4, 4].Data = "=SUM(E2:E4)";

                // Format the Total row with Bold and a gorgeous, extremely soft lilac/plum pastel background
                var lilaPastel = new SolidColorBrush(Color.FromRgb(245, 235, 250));
                for (int col = 0; col <= 4; col++)
                {
                    sheet.Cells[col, 4].Style.FontBold = true;
                    sheet.Cells[col, 4].Style.Background = lilaPastel;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Spreadsheet Error: {ex.Message}");
            }
        }

        private void InitializeMap()
        {
            try
            {
                mapFiles = GetFiles("Maps", true);
                if (mapFiles.Count == 0)
                {
                    MessageBox.Show("Map initialization: No .shp files found under the 'Maps' folder.");
                    return;
                }

                for (int i = 0; i < mapFiles.Count; i++)
                {
                    if (mapFiles[i].Name == "Argentina.shp")
                    {
                        mapIndex = i;
                        break;
                    }
                }

                MapLayer mapLayer = new MapLayer();
                coverageMap.Layers.Add(mapLayer);

                mapLayer.EnableHighlight = false;
                mapLayer.FillColors[0] = Color.FromRgb(221, 160, 221); // Beautiful Lilac/Plum matching the calendar!
                mapLayer.LineColor = Colors.LightGray;

                LoadMap(mapIndex, 0);

                var decorationLayer = new DecorationLayer(mapLayer.BoundingBox);
                coverageMap.Layers.Add(decorationLayer);

                double markerLat = Map.Latitude(31, 25, 'S');
                double markerLon = Map.Longitude(64, 11, 'W');
                string labelText = "MindFusion\nCordoba Office";

                var office = new DecorationBubble(
                    6, Colors.LimeGreen, Colors.White,
                    markerLat, markerLon)
                { Label = new MindFusion.Mapping.Label(labelText) };
                decorationLayer.Decorations.Add(office);

                coverageMap.ZoomFactor = 1.2;
                coverageMap.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"InitializeMap Error: {ex.Message}");
            }
        }

        private void LoadMap(int index, int layer)
        {
            try
            {
                MapLayer mapLayer = coverageMap.Layers[layer] as MapLayer;
                if (mapLayer != null && index < mapFiles.Count)
                {
                    Map map = new Map();
                    map.LoadFromFile(mapFiles[index].FullName);
                    mapLayer.Map = map;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"LoadMap File Error: {ex.Message}");
            }
        }

        private List<FileInfo> GetFiles(string folderName, bool master)
        {
            List<FileInfo> allFiles = new List<FileInfo>();
            string testDirName = master ? @"..\" + folderName + @"\" : folderName;

            for (int i = 0; i < 10; i++)
            {
                if (Directory.Exists(testDirName))
                    break;
                testDirName = @"..\" + testDirName;
            }

            if (Directory.Exists(testDirName))
            {
                var dir = new DirectoryInfo(testDirName);

                FileInfo[] files = dir.GetFiles("*.shp");
                foreach (FileInfo f in files)
                    allFiles.Add(f);

                DirectoryInfo[] directories = dir.GetDirectories();
                foreach (DirectoryInfo info in directories)
                {
                    List<FileInfo> subfiles = GetFiles(info.FullName, false);
                    if (subfiles.Count > 0)
                    {
                        allFiles.Add(new FileInfo(info.Name));
                        foreach (FileInfo file in subfiles)
                            allFiles.Add(file);
                    }
                }
            }

            return allFiles;
        }
    }
}
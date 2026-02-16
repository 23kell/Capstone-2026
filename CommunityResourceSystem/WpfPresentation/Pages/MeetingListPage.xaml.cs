using System;
using System.Collections.Generic;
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
using LogicLayer;
using DataDomain;
using System.Data;
using Xceed.Wpf.Toolkit;
using System.Collections.ObjectModel;
using LogicLayerInterfaces;

namespace WpfPresentation.Pages
{
    /// <summary>
    /// Creator: Cooper Wilson
    /// Created: 02/10/2026
    /// Summary: WPF Page for viewing lists of meetings
    /// Last Updated By: Cooper Wilson
    /// Last Updated: 02/10/2026
    /// What Was Changed: Initial Creation
    /// </summary>
    public partial class MeetingList : Page
    {
        private IMeetingManager _meetingManager;
        private List<Meeting> _meetings;
        private List<Button> _dataButtons;
        private UserVM _accessToken;
        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Default constructor for a MeetingListPage
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Updated to pass in _accessToken
        /// </summary>
        public MeetingList(UserVM accessToken)
        {
            InitializeComponent();
            _meetingManager = new MeetingManager();
            _meetings = new List<Meeting>();
            _dataButtons = new List<Button>();
            _accessToken = accessToken;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshActiveMeetingData();
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Clears the grid and rebuilds the list with all active meetings
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void RefreshActiveMeetingData()
        {
            _meetings.Clear();
            _meetings = _meetingManager.GetMeetingsByActive();
            _dataButtons = [];
            FillDataGrid(_meetings);
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Clears any old data and fills grid with supplied list of meetings
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/13/2026
        /// What Was Changed: Fixed the display overlapping rows after updating a meeting
        /// </summary>
        private void FillDataGrid(List<Meeting> meetings)
        {
            RowDefinition headerRow = grdMeeting.RowDefinitions[0];
            grdMeeting.RowDefinitions.Clear();
            var childrenToAdd = grdMeeting.Children.Cast<UIElement>()
                                        .Where(child => Grid.GetRow(child) == 0)
                                        .ToList();
            grdMeeting.Children.Clear();
            foreach (var child in childrenToAdd)
            {
                grdMeeting.Children.Add(child);
            }
            grdMeeting.RowDefinitions.Add(headerRow);
            if(_meetings.Count > 0)
            {
                for (int row = 1; row <= _meetings.Count; row++)
                {
                    grdMeeting.RowDefinitions.Add(new RowDefinition
                    {
                        Height = new GridLength(30)
                    });
                    Label nameLabel = new Label
                    {
                        Content = _meetings[row - 1].MeetingName,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(0, 0, 0, 1)
                    };
                    Grid.SetColumn(nameLabel, 0);
                    Grid.SetRow(nameLabel, row);
                    grdMeeting.Children.Add(nameLabel);

                    Label groupLabel = new Label
                    {
                        Content = _meetings[row - 1].MeetingType,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(1, 0, 1, 1)
                    };
                    Grid.SetColumn(groupLabel, 1);
                    Grid.SetRow(groupLabel, row);
                    grdMeeting.Children.Add(groupLabel);

                    Label descriptionLabel = new Label
                    {
                        Content = _meetings[row - 1].MeetingDescription,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(0, 0, 0, 1)
                    };
                    Grid.SetColumn(descriptionLabel, 2);
                    Grid.SetRow(descriptionLabel, row);
                    grdMeeting.Children.Add(descriptionLabel);

                    Label frequencyLabel = new Label
                    {
                        Content = _meetings[row - 1].MeetingFrequency,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(1, 0, 1, 1)
                    };
                    Grid.SetColumn(frequencyLabel, 3);
                    Grid.SetRow(frequencyLabel, row);
                    grdMeeting.Children.Add(frequencyLabel);

                    Label locationLabel = new Label
                    {
                        Content = _meetings[row - 1].MeetingAddress,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(0, 0, 0, 1)
                    };
                    Grid.SetColumn(locationLabel, 4);
                    Grid.SetRow(locationLabel, row);
                    grdMeeting.Children.Add(locationLabel);

                    Label timeLabel = new Label
                    {
                        Content = (_meetings[row - 1].EndTime - _meetings[row - 1].StartTime).TotalMinutes.ToString() + "min",
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(1, 0, 1, 1)
                    };
                    Grid.SetColumn(timeLabel, 5);
                    Grid.SetRow(timeLabel, row);
                    grdMeeting.Children.Add(timeLabel);

                    Button viewDetailsButton = new Button
                    {
                        Content = "View Details",
                        Tag = _meetings[row - 1].MeetingID,
                        Margin = new Thickness(10, 0, 10, 0)
                    };
                    viewDetailsButton.Click += DynamicViewDetailsButton_Click;
                    _dataButtons.Add(viewDetailsButton);

                    Label viewDetailsLabel = new Label
                    {
                        Content = viewDetailsButton,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(0, 0, 0, 1),
                    };
                    Grid.SetColumn(viewDetailsLabel, 6);
                    Grid.SetRow(viewDetailsLabel, row);
                    grdMeeting.Children.Add(viewDetailsLabel);

                    Button viewAnnouncementsButton = new Button
                    {
                        Content = "View Announcements",
                        Tag = _meetings[row - 1].MeetingID,
                        HorizontalAlignment = HorizontalAlignment.Center,
                        Margin = new Thickness(10, 0, 10, 0)
                    };
                    viewAnnouncementsButton.Click += DynamicViewAnnouncementsButton_Click;
                    _dataButtons.Add(viewAnnouncementsButton);

                    Label viewAnnouncementsLabel = new Label
                    {
                        Content = viewAnnouncementsButton,
                        BorderBrush = Brushes.Black,
                        BorderThickness = new Thickness(1, 0, 1, 1),
                    };
                    Grid.SetColumn(viewAnnouncementsLabel, 7);
                    Grid.SetRow(viewAnnouncementsLabel, row);
                    grdMeeting.Children.Add(viewAnnouncementsLabel);
                }
            } 
            else
            {
                grdMeeting.RowDefinitions.Add(new RowDefinition
                {

                });
                Label noDataLabel = new Label
                {
                    Content = "No meetings found.",
                    HorizontalContentAlignment = HorizontalAlignment.Center,
                    VerticalContentAlignment = VerticalAlignment.Center
                };
                Grid.SetRow(noDataLabel, 1);
                Grid.SetColumnSpan(noDataLabel, 8);
                grdMeeting.Children.Add(noDataLabel);
            }
           
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Click event given to every view details button,
        ///          opens the view details page for the appropriate meeting
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DynamicViewDetailsButton_Click(object sender, RoutedEventArgs e)
        {
            if(sender is Button btn)
            {
                foreach (var button in _dataButtons)
                {
                    if(button.Tag == btn.Tag)
                    {
                        foreach (var meeting in _meetings)
                        {
                            if (meeting.MeetingID == (int)button.Tag)
                            {
                                CreateOrEditMeetingPage editPage = new CreateOrEditMeetingPage(_meetingManager, meeting, _accessToken);
                                NavigationService.Navigate(editPage);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Creator: Cooper Wilson
        /// Created: 02/10/2026
        /// Summary: Click event given to every view announcements button,
        ///          opens the view announcements page for the appropriate meeting
        /// Last Updated By: Cooper Wilson
        /// Last Updated: 02/10/2026
        /// What Was Changed: Initial Creation
        /// </summary>
        private void DynamicViewAnnouncementsButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                foreach (var button in _dataButtons)
                {
                    if (button.Tag == btn.Tag)
                    {
                        foreach (var meeting in _meetings)
                        {
                            if(meeting.MeetingID == (int)button.Tag)
                            {
                                // Not necessary, just shows that the meeting can be passed in to something
                                System.Windows.MessageBox.Show("View Announcements for meeting: " + meeting.MeetingID);

                            }
                        }
                    }
                }
            }
        }
    }
}

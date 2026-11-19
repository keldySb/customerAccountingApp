using finalExam_diplom_.classes;
using finalExam_diplom_.classes.databaseTables;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace finalExam_diplom_.forms
{
    public partial class addAndChangeForm : Window
    {
        private ClientsRequestTable? _clientData;

        private readonly HttpClient _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:7070/")
        };

        public addAndChangeForm(ClientsRequestTable clientData)
        {
            InitializeComponent();

            _clientData = clientData;
            Loaded += AddAndChangeForm_Loaded;
        }

        private async void AddAndChangeForm_Loaded(object sender, RoutedEventArgs e)
        {
            await LoadClienteData();
            SetVisibility();
        }

        private void SetVisibility()
        {
            int? statusId = _clientData.Status_id;

            if (statusId == 1 || statusId == 3)
            {
                addTaskButton.Visibility = Visibility.Visible;
                dispatcherDescriptionTextBox.IsEnabled = true;
                priorityComboBox.IsEnabled = true;
                statusComboBox.IsEnabled = true;
                plannedTimeDatePicker.IsEnabled = true;
            }
            bool showDispatcher = statusId == 2 || statusId == 3 || statusId == 4 || statusId == 5;
            bool showOrganization = statusId == 3 || (statusId == 4 && organizationDescriptionTextBox.Text != null) || statusId == 5;
            bool showClosedTimeAndComment = statusId == 5;
            bool canEditDispatcherDescription = statusId == 1 || statusId == 3;
            bool showDispatcherDescription = canEditDispatcherDescription || !string.IsNullOrWhiteSpace(_clientData.Dispatcher_description);
            bool showWorkComments = statusId == 5;
            bool showTccWorkComment = showWorkComments && !string.IsNullOrWhiteSpace(_clientData.Work_comment);
            bool showUkWorkComment = showWorkComments && !string.IsNullOrWhiteSpace(_clientData.Uk_work_comment);

            dispatcherLabel.Visibility = showDispatcher ? Visibility.Visible : Visibility.Collapsed;
            dispatcherComboBox.Visibility = showDispatcher ? Visibility.Visible : Visibility.Collapsed;
            dispatcherDescriptionTextBox.IsEnabled = canEditDispatcherDescription;

            UKTextBlock.Visibility = showOrganization ? Visibility.Visible : Visibility.Collapsed;
            organizationDescriptionLabel.Visibility = showOrganization ? Visibility.Visible : Visibility.Collapsed;
            organizationDescriptionTextBox.Visibility = showOrganization ? Visibility.Visible : Visibility.Collapsed;
            decisionLabel.Visibility = showOrganization ? Visibility.Visible : Visibility.Collapsed;
            decisionTextBox.Visibility = showOrganization ? Visibility.Visible : Visibility.Collapsed;

            closedTimeLabel.Visibility = showClosedTimeAndComment ? Visibility.Visible : Visibility.Collapsed;
            closedTimeDatePicker.Visibility = showClosedTimeAndComment ? Visibility.Visible : Visibility.Collapsed;

            workCommentLabel.Visibility = showTccWorkComment ? Visibility.Visible : Visibility.Collapsed;
            workCommentTextBox.Visibility = showTccWorkComment ? Visibility.Visible : Visibility.Collapsed;

            ukWorkCommentLabel.Visibility = showUkWorkComment ? Visibility.Visible : Visibility.Collapsed;
            ukWorkCommentTextBox.Visibility = showUkWorkComment ? Visibility.Visible : Visibility.Collapsed;

            clientDescriptionLabel.Visibility = !string.IsNullOrWhiteSpace(_clientData.Client_description) ? Visibility.Visible : Visibility.Collapsed;
            clientDescriptionTextBox.Visibility = !string.IsNullOrWhiteSpace(_clientData.Client_description) ? Visibility.Visible : Visibility.Collapsed;

            dispatcherDescriptionLabel.Visibility = showDispatcherDescription ? Visibility.Visible : Visibility.Collapsed;
            dispatcherDescriptionTextBox.Visibility = showDispatcherDescription ? Visibility.Visible : Visibility.Collapsed;
        }

        private async Task LoadClienteData()
        {
            DictionaryClass dictionary = new DictionaryClass();

            priorityComboBox.ItemsSource = await dictionary.GetPriorityAsync();
            priorityComboBox.SelectedValuePath = "Id";
            priorityComboBox.DisplayMemberPath = "Name";

            List<DictionaryItems> statuses = await dictionary.GetStatusAsync();

            int? currentStatusId = _clientData.Status_id;

            if (currentStatusId == 1)
                statuses = statuses.Where(status => status.Id == 2).ToList();
            else if (currentStatusId == 3)
                statuses = statuses.Where(status => status.Id == 4).ToList();
            else
                statuses = statuses.Where(status => status.Id == currentStatusId).ToList();

            statusComboBox.ItemsSource = statuses;
            statusComboBox.SelectedValuePath = "Id";
            statusComboBox.DisplayMemberPath = "Name";

            dispatcherComboBox.ItemsSource = await dictionary.GetManagerAsync();
            dispatcherComboBox.SelectedValuePath = "Id";
            dispatcherComboBox.DisplayMemberPath = "Name";

            dispatcherComboBox.SelectedValue = CurrentUser.Id;

            organizationTextBox.Text = _clientData.Organization;
            organizationDescriptionTextBox.Text = _clientData.Organization_Comment;

            decisionTextBox.Text = _clientData.Uk_decision == 1
            ? "Проблема на стороне УК"
            : _clientData.Uk_decision == 2
                ? "Проблема на нашей стороне"
                : "Решение не указано";

            reasonTextBox.Text = _clientData.Reason;
            categoryTextBox.Text = _clientData.Category;
            durationTextBox.Text = _clientData.Regularity;
            clientTextBox.Text = _clientData.Fio;
            addressTextBox.Text = _clientData.Address;

            clientDescriptionTextBox.Text = _clientData.Client_description;
            dispatcherDescriptionTextBox.Text = _clientData.Dispatcher_description;

            createdTimeDatePicker.SelectedDate = _clientData.Created_time;
            plannedTimeDatePicker.SelectedDate = _clientData.Planned_time;
            closedTimeDatePicker.SelectedDate = _clientData.Closed_time;

            workCommentTextBox.Text = _clientData.Work_comment;
            ukWorkCommentTextBox.Text = _clientData.Uk_work_comment;

            if ((_clientData.Status_id == 1 || _clientData.Status_id == 3) && statusComboBox.Items.Count > 0)
                statusComboBox.SelectedIndex = 0;
            else
                statusComboBox.SelectedValue = _clientData.Status_id;
            priorityComboBox.SelectedValue = _clientData.Priority_id;

            await LoadCommentsAsync();
        }

        private async Task LoadCommentsAsync()
        {
            List<RequestCommentDto> comments = await _httpClient.GetFromJsonAsync<List<RequestCommentDto>>($"api/requests/{_clientData.Id}/comments") ?? new List<RequestCommentDto>();

            commentsList.ItemsSource = comments;
        }

        private async void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (plannedTimeDatePicker.SelectedDate != null && priorityComboBox.SelectedValue != null && statusComboBox.SelectedValue != null)
            {
                if (plannedTimeDatePicker.SelectedDate.Value.Date >= DateTime.Today)
                {
                    ClientsRequestTable NewData = new ClientsRequestTable();

                    NewData.Id = _clientData.Id;
                    NewData.Status_id = (int)statusComboBox.SelectedValue;
                    NewData.Priority_id = (int)priorityComboBox.SelectedValue;
                    NewData.Dispatcher_id = _clientData.Dispatcher_id ?? CurrentUser.Id;
                    NewData.Organization_id = _clientData.Organization_id;
                    NewData.Planned_time = plannedTimeDatePicker.SelectedDate;
                    NewData.Dispatcher_description = dispatcherDescriptionTextBox.Text;
                    NewData.Uk_decision = _clientData.Uk_decision;

                    var statusRequest = await _httpClient.PostAsJsonAsync("api/requests", NewData);

                    if (statusRequest.IsSuccessStatusCode)
                    {
                        Close();
                    }
                    else
                    {
                        MessageBox.Show("Не удалось сохранить изменения");
                    }
                }
                else { MessageBox.Show("Срок выполенения не может быть меньше текущей даты"); }

            }
            else { MessageBox.Show("Не все поля заполнены"); }

        }
    }
}

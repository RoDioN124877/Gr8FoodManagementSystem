using System.Data;
using Gr8FoodManagementSystem.Models;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem.Forms;

public class FeedbackManagementForm : Form
{
    private readonly LoggedInUser _currentUser;
    private readonly bool _managerMode;
    private readonly DataGridView _feedbackGrid;
    private readonly TextBox _messageTextBox;
    private readonly Button _saveButton;

    public FeedbackManagementForm(LoggedInUser currentUser, bool managerMode)
    {
        _currentUser = currentUser;
        _managerMode = managerMode;

        Text = managerMode ? "Feedback Management" : "Send Feedback";
        Width = 980;
        Height = 620;
        StartPosition = FormStartPosition.CenterParent;

        _feedbackGrid = UiHelper.CreateReadOnlyGrid(20, 20, 920, 360);
        _feedbackGrid.SelectionChanged += FeedbackGrid_SelectionChanged;

        var messageLabel = new Label
        {
            Text = managerMode ? "Manager Response" : "Customer Feedback",
            Left = 20,
            Top = 400,
            Width = 160
        };

        _messageTextBox = new TextBox
        {
            Left = 20,
            Top = 425,
            Width = 920,
            Height = 90,
            Multiline = true
        };

        _saveButton = new Button
        {
            Text = managerMode ? "Save Response" : "Submit Feedback",
            Left = 660,
            Top = 530,
            Width = 140,
            Height = 35
        };
        _saveButton.Click += SaveButton_Click;

        var refreshButton = new Button { Text = "Refresh", Left = 810, Top = 530, Width = 130, Height = 35 };
        refreshButton.Click += (_, _) => LoadData();

        Controls.Add(_feedbackGrid);
        Controls.Add(messageLabel);
        Controls.Add(_messageTextBox);
        Controls.Add(_saveButton);
        Controls.Add(refreshButton);

        LoadData();
    }

    private void LoadData()
    {
        _feedbackGrid.DataSource = _managerMode
            ? AppServices.FeedbackService.GetFeedbackForManager()
            : AppServices.FeedbackService.GetCompletedOrdersForFeedback(_currentUser.UserId);

        _feedbackGrid.ClearSelection();
        _messageTextBox.Clear();
    }

    private void FeedbackGrid_SelectionChanged(object? sender, EventArgs e)
    {
        if (!_managerMode || _feedbackGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            return;
        }

        _messageTextBox.Text = Convert.ToString(rowView["ResponseText"]) ?? string.Empty;
    }

    private void SaveButton_Click(object? sender, EventArgs e)
    {
        if (_feedbackGrid.CurrentRow?.DataBoundItem is not DataRowView rowView)
        {
            UiHelper.ShowError(_managerMode ? "Please select feedback first." : "Please select a completed order first.");
            return;
        }

        try
        {
            if (_managerMode)
            {
                var feedbackId = Convert.ToInt32(rowView["FeedbackId"]);
                AppServices.FeedbackService.SaveManagerResponse(feedbackId, _currentUser.UserId, _messageTextBox.Text.Trim());
                UiHelper.ShowInfo("Feedback response saved successfully.");
            }
            else
            {
                var orderId = Convert.ToInt32(rowView["OrderId"]);
                AppServices.FeedbackService.SubmitFeedback(orderId, _currentUser.UserId, _messageTextBox.Text.Trim());
                UiHelper.ShowInfo("Feedback submitted successfully.");
            }

            LoadData();
        }
        catch (BusinessException exception)
        {
            UiHelper.ShowError(exception.Message);
        }
        catch (Exception exception)
        {
            UiHelper.ShowError($"Feedback action failed.\n{exception.Message}");
        }
    }
}

using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Collections;

namespace pr13_2_panarin
{
    public partial class Form1 : Form
    {
        private DataGridViewColumn dataGridViewColumn1 = null;
        private DataGridViewColumn dataGridViewColumn2 = null;
        private DataGridViewColumn dataGridViewColumn3 = null;
        private DataGridViewColumn dataGridViewColumn4 = null;
        private DataGridViewColumn dataGridViewColumn5 = null;

        private IList<Student> studentList = new List<Student>();

        private void initDataGridView()
        {
            try
            {
                dataGridView1.DataSource = null;
                dataGridView1.Columns.Clear();
                dataGridView1.Columns.Add(getDataGridViewColumn1());
                dataGridView1.Columns.Add(getDataGridViewColumn2());
                dataGridView1.Columns.Add(getDataGridViewColumn3());
                dataGridView1.Columns.Add(GetDataGridViewColumn4());
                dataGridView1.Columns.Add(GetDataGridViewColumn5());
                dataGridView1.AutoResizeColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при инициализации таблицы: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataGridViewColumn getDataGridViewColumn1()
        {
            if (dataGridViewColumn1 == null)
            {
                dataGridViewColumn1 = new DataGridViewTextBoxColumn();
                dataGridViewColumn1.Name = "NameColumn";
                dataGridViewColumn1.HeaderText = "Имя";
                dataGridViewColumn1.ValueType = typeof(string);
                dataGridViewColumn1.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn1;
        }

        private DataGridViewColumn getDataGridViewColumn2()
        {
            if (dataGridViewColumn2 == null)
            {
                dataGridViewColumn2 = new DataGridViewTextBoxColumn();
                dataGridViewColumn2.Name = "SurnameColumn";
                dataGridViewColumn2.HeaderText = "Фамилия";
                dataGridViewColumn2.ValueType = typeof(string);
                dataGridViewColumn2.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn2;
        }

        private DataGridViewColumn getDataGridViewColumn3()
        {
            if (dataGridViewColumn3 == null)
            {
                dataGridViewColumn3 = new DataGridViewTextBoxColumn();
                dataGridViewColumn3.Name = "RecordBookColumn";
                dataGridViewColumn3.HeaderText = "Зачетка";
                dataGridViewColumn3.ValueType = typeof(string);
                dataGridViewColumn3.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn3;
        }

        private DataGridViewColumn GetDataGridViewColumn4()
        {
            if (dataGridViewColumn4 == null)
            {
                dataGridViewColumn4 = new DataGridViewTextBoxColumn();
                dataGridViewColumn4.Name = "FacultyColumn";
                dataGridViewColumn4.HeaderText = "Факультет";
                dataGridViewColumn4.ValueType = typeof(string);
                dataGridViewColumn4.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn4;
        }

        private DataGridViewColumn GetDataGridViewColumn5()
        {
            if (dataGridViewColumn5 == null)
            {
                dataGridViewColumn5 = new DataGridViewTextBoxColumn();
                dataGridViewColumn5.Name = "GroupColumn";
                dataGridViewColumn5.HeaderText = "Группа";
                dataGridViewColumn5.ValueType = typeof(string);
                dataGridViewColumn5.Width = dataGridView1.Width / 5;
            }
            return dataGridViewColumn5;
        }

        private void AddStudent(string name, string surname, string recordBookNumber, string group, string facultet)
        {
            try
            {
                foreach (Student student in studentList)
                {
                    if (student.getRecordBookNumber() == recordBookNumber)
                    {
                        MessageBox.Show("Студент с таким номером зачетки уже существует",
                            "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                Student newStudent = new Student(name, surname, recordBookNumber, group, facultet);
                studentList.Add(newStudent);
                ShowListInGrid();

                ClearInputFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при добавлении студента: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DeleteStudent(int index)
        {
            try
            {
                if (index >= 0 && index < studentList.Count)
                {
                    studentList.RemoveAt(index);
                    ShowListInGrid();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении студента: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowListInGrid()
        {
            try
            {
                dataGridView1.Rows.Clear();

                foreach (Student s in studentList)
                {
                    DataGridViewRow row = new DataGridViewRow();

                    DataGridViewTextBoxCell cell1 = new DataGridViewTextBoxCell();
                    DataGridViewTextBoxCell cell2 = new DataGridViewTextBoxCell();
                    DataGridViewTextBoxCell cell3 = new DataGridViewTextBoxCell();
                    DataGridViewTextBoxCell cell4 = new DataGridViewTextBoxCell();
                    DataGridViewTextBoxCell cell5 = new DataGridViewTextBoxCell();

                    cell1.ValueType = typeof(string);
                    cell1.Value = s.getName();

                    cell2.ValueType = typeof(string);
                    cell2.Value = s.getSurname();

                    cell3.ValueType = typeof(string);
                    cell3.Value = s.getRecordBookNumber();

                    cell4.ValueType = typeof(string);
                    cell4.Value = s.getFacultet();

                    cell5.ValueType = typeof(string);
                    cell5.Value = s.getGroup();

                    row.Cells.Add(cell1);
                    row.Cells.Add(cell2);
                    row.Cells.Add(cell3);
                    row.Cells.Add(cell4);
                    row.Cells.Add(cell5);

                    dataGridView1.Rows.Add(row);
                }

                this.Text = $"Список студентов (Всего: {studentList.Count})";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при отображении списка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputFields()
        {
            textBoxName.Text = "";
            textBoxSurname.Text = "";
            textBoxNumber.Text = "";
            textBoxFacultet.Text = "";
            textBoxGroup.Text = "";
        }

        private bool ValidateInputFields()
        {
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите имя студента", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxSurname.Text))
            {
                MessageBox.Show("Введите фамилию студента", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxSurname.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxNumber.Text))
            {
                MessageBox.Show("Введите номер зачетки", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxFacultet.Text))
            {
                MessageBox.Show("Введите факультет", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxFacultet.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxGroup.Text))
            {
                MessageBox.Show("Введите группу", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBoxGroup.Focus();
                return false;
            }

            foreach (char c in textBoxNumber.Text)
            {
                if (!char.IsDigit(c))
                {
                    MessageBox.Show("Номер зачетки должен содержать только цифры",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBoxNumber.Focus();
                    return false;
                }
            }

            return true;
        }

        private void EditStudent(int index)
        {
            try
            {
                if (index >= 0 && index < studentList.Count)
                {
                    Student student = studentList[index];

                    textBoxName.Text = student.getName();
                    textBoxSurname.Text = student.getSurname();
                    textBoxNumber.Text = student.getRecordBookNumber();
                    textBoxFacultet.Text = student.getFacultet();
                    textBoxGroup.Text = student.getGroup();

                    button1.Text = "Обновить";

                    button1.Tag = index;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при редактировании: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        public Form1()
        {
            InitializeComponent();
            initDataGridView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Список студентов (Всего: 0)";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInputFields())
                    return;

                if (button1.Text == "Обновить" && button1.Tag != null)
                {
                    int index = (int)button1.Tag;

                    string newRecordBookNumber = textBoxNumber.Text;
                    bool isDuplicate = false;

                    for (int i = 0; i < studentList.Count; i++)
                    {
                        if (i != index && studentList[i].getRecordBookNumber() == newRecordBookNumber)
                        {
                            isDuplicate = true;
                            break;
                        }
                    }

                    if (isDuplicate)
                    {
                        MessageBox.Show("Студент с таким номером зачетки уже существует",
                            "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    Student student = studentList[index];
                    student.setName(textBoxName.Text);
                    student.setSurname(textBoxSurname.Text);
                    student.setRecordBookNumber(textBoxNumber.Text);
                    student.setFacultet(textBoxFacultet.Text);
                    student.setGroup(textBoxGroup.Text);

                    button1.Text = "Добавить";
                    button1.Tag = null;

                    ShowListInGrid();
                    ClearInputFields();

                    MessageBox.Show("Данные студента успешно обновлены",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    AddStudent(textBoxName.Text, textBoxSurname.Text,
                        textBoxNumber.Text, textBoxGroup.Text, textBoxFacultet.Text);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedCells.Count > 0)
                {
                    int selectedRow = dataGridView1.SelectedCells[0].RowIndex;

                    if (selectedRow >= 0 && selectedRow < studentList.Count)
                    {
                        DialogResult dr = MessageBox.Show(
                            $"Удалить студента {studentList[selectedRow].getName()} " +
                            $"{studentList[selectedRow].getSurname()}?",
                            "Подтверждение удаления",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                        if (dr == DialogResult.Yes)
                        {
                            DeleteStudent(selectedRow);

                            if (button1.Text == "Обновить")
                            {
                                button1.Text = "Добавить";
                                button1.Tag = null;
                                ClearInputFields();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0 && e.RowIndex < studentList.Count)
                {
                    EditStudent(e.RowIndex);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
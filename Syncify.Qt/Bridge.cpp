#include <QMainWindow>
#include <QMessageBox>
#include <QString>
#include <QDialog>
#include <QDialogButtonBox>
#include <QFormLayout>
#include <QSpinBox>
#include <QVBoxLayout>

extern "C" __declspec(dllexport)
void ShowMessage(
    void* parent,
    const char* title,
    const char* message)
{
    auto* window = static_cast<QMainWindow*>(parent);

    QMessageBox dialog(window);

    dialog.setOption(
        QMessageBox::Option::DontUseNativeDialog);

    dialog.setWindowTitle(QString::fromUtf8(title));
    dialog.setText(QString::fromUtf8(message));
    dialog.setIcon(QMessageBox::Information);
    dialog.setStandardButtons(QMessageBox::Ok);

    dialog.exec();
}

extern "C" __declspec(dllexport)
int ShowSettings(void* parent, int currentPort)
{
    auto* window = static_cast<QMainWindow*>(parent);

    QDialog dialog(window);
    dialog.setWindowTitle("Syncify - Settings");
    dialog.setMinimumWidth(360);

    auto* layout = new QVBoxLayout(&dialog);
    auto* form = new QFormLayout();

    auto* portInput = new QSpinBox(&dialog);
    portInput->setRange(1, 65535);
    portInput->setValue(currentPort);

    form->addRow("Server port:", portInput);
    layout->addLayout(form);

    auto* buttons = new QDialogButtonBox(
        QDialogButtonBox::Ok | QDialogButtonBox::Cancel,
        &dialog);

    QObject::connect(
        buttons, &QDialogButtonBox::accepted,
        &dialog, &QDialog::accept);

    QObject::connect(
        buttons, &QDialogButtonBox::rejected,
        &dialog, &QDialog::reject);

    layout->addWidget(buttons);

    if (dialog.exec() == QDialog::Accepted)
        return portInput->value();
    
    return 0;
}
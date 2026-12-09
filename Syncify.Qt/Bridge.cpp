#include <QMainWindow>
#include <QMessageBox>
#include <QString>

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

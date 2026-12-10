#include <QMainWindow>
#include <QMessageBox>
#include <QString>
#include <QDialog>
#include <QDialogButtonBox>
#include <QFormLayout>
#include <QSpinBox>
#include <QVBoxLayout>
#include <QJsonDocument>
#include <QJsonObject>
#include <QByteArray>
#include <cstring>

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
int ShowSettingsJson(
    void* parent,
    const char* json,
    char** resultJson)
{
    if (!resultJson)
        return -1;

    *resultJson = nullptr;

    if (!json)
        return -1;

    try
    {
        auto document = QJsonDocument::fromJson(
            QByteArray(json));

        if (!document.isObject())
            return -1;

        QJsonObject config = document.object();

        auto* window = static_cast<QMainWindow*>(parent);

        QDialog dialog(window);
        dialog.setWindowTitle("Syncify - Settings");
        dialog.setMinimumWidth(360);

        auto* layout = new QVBoxLayout(&dialog);
        auto* form = new QFormLayout();

        auto* portInput = new QSpinBox(&dialog);
        portInput->setRange(1, 65535);
        portInput->setValue(
            config.value("serverPort").toInt(8080));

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

        if (dialog.exec() != QDialog::Accepted)
            return 0;

        config["serverPort"] = portInput->value();

        QByteArray output = QJsonDocument(config)
            .toJson(QJsonDocument::Compact);

        auto* buffer = new char[output.size() + 1];

        std::memcpy(
            buffer, output.constData(), output.size());

        buffer[output.size()] = '\0';

        *resultJson = buffer;

        return 1;
    }
    catch (...)
    {
        return -1;
    }
}

extern "C" __declspec(dllexport)
void FreeSettingsJson(char* json)
{
    delete[] json;
}
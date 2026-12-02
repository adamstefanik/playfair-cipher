using System.Runtime.InteropServices;
using System.Windows;
using PlayfairCipher.Core.Model;
using PlayfairCipher.Core.Services;
using PlayfairCipher.Wpf.Common;

namespace PlayfairCipher.Wpf.ViewModels;

public class MainViewModel : ObservableObject
{
    private string _key = "MONARCHY";
    private AlphabetMode _selectedAlphabetMode = AlphabetMode.Czech;
    private string _inputPlainText = "";
    private string _inputCipherText = "";
    private string _resultText = "";
    private string _matrixLetters = "";
    private string _filteredInputPreview = "";
    private string _bigramsPreview = "";
    private bool _isKeyValid;
    private string _validationMessage = "";
    private string _statusMessage = "Ready.";

    public MainViewModel()
    {
        EncryptCommand = new RelayCommand(_ => Encrypt(), _ => IsKeyValid && FilteredInputPreview != "");
        DecryptCommand = new RelayCommand(_ => Decrypt(), _ => IsKeyValid && !string.IsNullOrWhiteSpace(InputCipherText));
        ClearCommand = new RelayCommand(_ => Clear());
        CopyResultCommand = new RelayCommand(_ => CopyResult(), _ => ResultText != "");

        UpdateMatrix();
    }

    public RelayCommand EncryptCommand { get; }
    public RelayCommand DecryptCommand { get; }
    public RelayCommand ClearCommand { get; }
    public RelayCommand CopyResultCommand { get; }

    public string Key
    {
        get => _key;
        set
        {
            if (SetProperty(ref _key, value))
            {
                UpdateMatrix();
            }
        }
    }

    public AlphabetMode SelectedAlphabetMode
    {
        get => _selectedAlphabetMode;
        set
        {
            if (SetProperty(ref _selectedAlphabetMode, value))
            {
                OnPropertyChanged(nameof(IsEnglish));
                UpdateMatrix();
                UpdateFilteredInput();
            }
        }
    }

    // Pre prepínač v okne: zaškrtnutý = EN, nezaškrtnutý = CZ.
    public bool IsEnglish
    {
        get => SelectedAlphabetMode == AlphabetMode.English;
        set => SelectedAlphabetMode = value ? AlphabetMode.English : AlphabetMode.Czech;
    }

    public string InputPlainText
    {
        get => _inputPlainText;
        set
        {
            if (SetProperty(ref _inputPlainText, value))
            {
                UpdateFilteredInput();
            }
        }
    }

    public string InputCipherText
    {
        get => _inputCipherText;
        set => SetProperty(ref _inputCipherText, value);
    }

    public string ResultText
    {
        get => _resultText;
        private set
        {
            SetProperty(ref _resultText, value);
            CopyResultCommand.RaiseCanExecuteChanged();
        }
    }

    // 25 písmen tabuľky po riadkoch, okno z každého vytvorí jedno políčko.
    public string MatrixLetters
    {
        get => _matrixLetters;
        private set => SetProperty(ref _matrixLetters, value);
    }

    public string FilteredInputPreview
    {
        get => _filteredInputPreview;
        private set => SetProperty(ref _filteredInputPreview, value);
    }

    public string BigramsPreview
    {
        get => _bigramsPreview;
        private set => SetProperty(ref _bigramsPreview, value);
    }

    public bool IsKeyValid
    {
        get => _isKeyValid;
        private set => SetProperty(ref _isKeyValid, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        private set => SetProperty(ref _validationMessage, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    private void UpdateMatrix()
    {
        try
        {
            MatrixLetters = new PlayfairMatrix(Key, SelectedAlphabetMode).Letters;
            ValidationMessage = "Filtered key: " + TextFilter.FilterKey(Key, SelectedAlphabetMode);
            IsKeyValid = true;
        }
        catch (ArgumentException ex)
        {
            MatrixLetters = "";
            ValidationMessage = "Error: " + ex.Message;
            IsKeyValid = false;
        }
    }

    private void UpdateFilteredInput()
    {
        FilteredInputPreview = TextFilter.FilterForEncryption(InputPlainText, SelectedAlphabetMode);
        BigramsPreview = string.Join(' ', BigramParser.ParseToBigrams(FilteredInputPreview));
    }

    private void Encrypt()
    {
        ResultText = PlayfairCipherService.Encrypt(InputPlainText, Key, SelectedAlphabetMode);
        StatusMessage = "Text encrypted.";
    }

    private void Decrypt()
    {
        try
        {
            ResultText = PlayfairCipherService.Decrypt(InputCipherText, Key, SelectedAlphabetMode);
            StatusMessage = "Text decrypted.";
        }
        catch (ArgumentException ex)
        {
            ResultText = "";
            StatusMessage = "Error: " + ex.Message;
        }
    }

    private void Clear()
    {
        InputPlainText = "";
        InputCipherText = "";
        ResultText = "";
        StatusMessage = "Ready.";
    }

    private void CopyResult()
    {
        try
        {
            Clipboard.SetText(ResultText);
            StatusMessage = "Result copied to clipboard.";
        }
        catch (ExternalException)
        {
            // Schránku môže mať práve otvorenú iná aplikácia.
            StatusMessage = "Error: Clipboard is not available, try again.";
        }
    }
}

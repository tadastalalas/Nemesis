using TaleWorlds.Core.ViewModelCollection.ImageIdentifiers;
using TaleWorlds.Library;

namespace Nemesis.UI;

// NEM-FEATURE: Data of the speaking lord (icon + name above his head, portrait + words side panel) | gate: see NemesisMissionView
public sealed class NemesisMissionVM : ViewModel
{
    // Values before the first shout; the name panel is hidden until then.
    private const int InitialFontSize = 12;
    private const string InitialColor = "#FFFFFFFF";

    private string _heroName = string.Empty;
    private bool _isVisible;
    private bool _isVisibleImage;
    private float _screenPositionX;
    private float _screenPositionY;
    private float _alphaFactor;
    private int _fontSize = InitialFontSize;
    private float _width;
    private float _height;
    private string _color = InitialColor;
    private string _voiceLineText = string.Empty;
    private CharacterImageIdentifierVM? _imageIdentifier;

    // Icon + name above the lord's head.

    [DataSourceProperty]
    public string HeroName
    {
        get => _heroName;
        set
        {
            if (value != _heroName)
            {
                _heroName = value;
                OnPropertyChangedWithValue(value, nameof(HeroName));
            }
        }
    }

    [DataSourceProperty]
    public bool IsVisible
    {
        get => _isVisible;
        set
        {
            if (value != _isVisible)
            {
                _isVisible = value;
                OnPropertyChangedWithValue(value, nameof(IsVisible));
            }
        }
    }

    [DataSourceProperty]
    public float ScreenPositionX
    {
        get => _screenPositionX;
        set
        {
            if (value != _screenPositionX)
            {
                _screenPositionX = value;
                OnPropertyChangedWithValue(value, nameof(ScreenPositionX));
            }
        }
    }

    [DataSourceProperty]
    public float ScreenPositionY
    {
        get => _screenPositionY;
        set
        {
            if (value != _screenPositionY)
            {
                _screenPositionY = value;
                OnPropertyChangedWithValue(value, nameof(ScreenPositionY));
            }
        }
    }

    [DataSourceProperty]
    public float AlphaFactor
    {
        get => _alphaFactor;
        set
        {
            if (value != _alphaFactor)
            {
                _alphaFactor = value;
                OnPropertyChangedWithValue(value, nameof(AlphaFactor));
            }
        }
    }

    [DataSourceProperty]
    public int FontSize
    {
        get => _fontSize;
        set
        {
            if (value != _fontSize)
            {
                _fontSize = value;
                OnPropertyChangedWithValue(value, nameof(FontSize));
            }
        }
    }

    [DataSourceProperty]
    public float Width
    {
        get => _width;
        set
        {
            if (value != _width)
            {
                _width = value;
                OnPropertyChangedWithValue(value, nameof(Width));
            }
        }
    }

    [DataSourceProperty]
    public float Height
    {
        get => _height;
        set
        {
            if (value != _height)
            {
                _height = value;
                OnPropertyChangedWithValue(value, nameof(Height));
            }
        }
    }

    // Relation colour of the icon, the names and the words.
    [DataSourceProperty]
    public string Color
    {
        get => _color;
        set
        {
            if (value != _color)
            {
                _color = value;
                OnPropertyChangedWithValue(value, nameof(Color));
            }
        }
    }

    // Portrait + name + words on the left side (general taunts only).

    [DataSourceProperty]
    public bool IsVisibleImage
    {
        get => _isVisibleImage;
        set
        {
            if (value != _isVisibleImage)
            {
                _isVisibleImage = value;
                OnPropertyChangedWithValue(value, nameof(IsVisibleImage));
            }
        }
    }

    [DataSourceProperty]
    public CharacterImageIdentifierVM? ImageIdentifier
    {
        get => _imageIdentifier;
        set
        {
            _imageIdentifier = value;
            OnPropertyChangedWithValue(value, nameof(ImageIdentifier));
        }
    }

    [DataSourceProperty]
    public string VoiceLineText
    {
        get => _voiceLineText;
        set
        {
            if (value != _voiceLineText)
            {
                _voiceLineText = value;
                OnPropertyChangedWithValue(value, nameof(VoiceLineText));
            }
        }
    }
}

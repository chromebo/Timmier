using System.Collections.Generic;
using Godot;

public static class Misc
{
    private static readonly char whitespace = char.Parse(" ");
    private static readonly char quote = char.Parse("\"");
    

    public static ImageTexture ResizeTexture(Texture2D text, int width, int height)
    {
        var img = text.GetImage();
        img.Resize(width, height);
        return ImageTexture.CreateFromImage(img);
    }


    // Не используется. Было актуально, когда аргументы к ProcessStartInfo заполнялись через ArgumentList
    public static List<string> ParseArgsLine(string cmd)
    {
        List<string> res = [];
        int argStartIndex = 0;
        int argEndIndex = 0;
        bool isQuoteDetected = false;
        string currentArg = string.Empty;
        
        for (int i = 0; i < cmd.Length; i++)
        {
            char value = cmd[i];

            if (value == quote && !isQuoteDetected)
            {
                argStartIndex = i + 1;
                isQuoteDetected = true;
            }
            else if (value == quote && isQuoteDetected)
            {
                argEndIndex = i;
                currentArg = cmd.Substr(argStartIndex, argEndIndex - argStartIndex);
                isQuoteDetected = false;
                argStartIndex = i + 1;
            }
            else if (!isQuoteDetected && value == whitespace)
            {
                argEndIndex = i;
                currentArg = cmd.Substr(argStartIndex, argEndIndex - argStartIndex);
                argStartIndex = i + 1;
            }
            else if (!isQuoteDetected && i == cmd.Length - 1)
            {
                argEndIndex = i + 1;
                currentArg = cmd.Substr(argStartIndex, argEndIndex - argStartIndex);
            }

            if (!string.IsNullOrWhiteSpace(currentArg))
            {
                res.Add(currentArg);
                currentArg = string.Empty;
            }
        }
        return res;
    }


    public static string DecodeCp866(string raw)
    {
        const string map = 
        "АБВГДЕЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ" +
        "абвгдежзийклмноп" +
        "░▒▓│┤╡╢╖╕╣║╗╝╜╛┐└┴┬├─┼╞╟╚╔╩╦╠═╬╧╨╤╥╙╘╒╓╫╪┘┌█▄▌▐▀" +
        "рстуфхцчшщъыьэюя" +
        "ЁёЄєЇїЎў°∙·√№¤■\u00A0";

        var chars = new char[raw.Length];
        for (int i = 0; i < raw.Length; i++)
        {
            byte b = (byte)raw[i];
            chars[i] = b >= 0x80 ? map[b - 0x80] : (char)b;
        }
        return new string(chars);

    }
}

using System;
using System.Collections.Generic;
using ConsolesForever.Client.Gui.Components;

namespace ArcAether.Screens;

internal sealed class LorePages
{
    private const int LineHeight = 10;
    private const uint Ink = 0xFF404040;

    private readonly List<string> _lines = new();
    private string _title = string.Empty;
    private string _entry = string.Empty;
    private int _width;
    private int _linesPerPage = 1;
    private int _page;

    internal bool HasPrevious => _page > 0;

    internal bool HasNext => (_page + 1) * _linesPerPage < _lines.Count;

    internal void Turn(int pages) => _page += pages;

    internal bool Fit(MenuPainter painter, string title, string entry, int width, int height)
    {
        int linesPerPage = Math.Max(height / LineHeight, 1);
        bool isSameEntry = title == _title && entry == _entry;
        if (isSameEntry && width == _width && linesPerPage == _linesPerPage)
            return false;
        _title = title;
        _entry = entry;
        _width = width;
        _linesPerPage = linesPerPage;
        _lines.Clear();
        if (title.Length > 0)
        {
            _lines.AddRange(painter.Wrap(title, width));
            _lines.Add(string.Empty);
        }

        if (entry.Length > 0)
            _lines.AddRange(painter.Wrap(entry, width));
        _page = isSameEntry ? Math.Min(_page, Math.Max(_lines.Count - 1, 0) / linesPerPage) : 0;
        return !isSameEntry && entry.Length > 0;
    }

    internal void Draw(MenuPainter painter, float x, float y)
    {
        int first = _page * _linesPerPage;
        int end = Math.Min(first + _linesPerPage, _lines.Count);
        for (int line = first; line < end; ++line)
            painter.Scaled(_lines[line], x, y + (line - first) * LineHeight, 1.0f, Ink, false);
    }
}

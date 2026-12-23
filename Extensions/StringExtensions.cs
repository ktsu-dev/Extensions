// Copyright (c) 2023-2026 ktsu-dev contributors

namespace ktsu.Extensions;

using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Extension methods for strings.
/// </summary>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Performance", "SYSLIB1045:Convert to 'GeneratedRegexAttribute'.", Justification = "Not available in all frameworks.")]
[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0057:Use range operator", Justification = "Not available in netstandard2.0")]
public static class StringExtensions
{
	/// <summary>
	/// Method that compares two strings using ordinal comparison.
	/// </summary>
	/// <param name="str">The string to compare.</param>
	/// <param name="value">The <paramref name="value"/> to compare to.</param>
	/// <returns>true if str starts with value; otherwise, false.</returns>
	public static bool StartsWithOrdinal(this string str, string value)
	{
		Ensure.NotNull(str);
		Ensure.NotNull(value);

		return str.StartsWith(value, StringComparison.Ordinal);
	}

	/// <summary>
	/// Method that compares two strings using ordinal comparison.
	/// </summary>
	/// <param name="str">The string to compare.</param>
	/// <param name="value">The <paramref name="value"/> to compare to.</param>
	/// <returns>true if str ends with value; otherwise, false.</returns>
	public static bool EndsWithOrdinal(this string str, string value)
	{
		Ensure.NotNull(str);
		Ensure.NotNull(value);

		return str.EndsWith(value, StringComparison.Ordinal);
	}

	/// <summary>
	/// Method that compares two strings using ordinal comparison.
	/// </summary>
	/// <param name="str">The string to compare.</param>
	/// <param name="value">The <paramref name="value"/> to compare to.</param>
	/// <returns>true if str contains value; otherwise, false.</returns>
	public static bool ContainsOrdinal(this string str, string value)
	{
		Ensure.NotNull(str);
		Ensure.NotNull(value);

#if NETSTANDARD2_0
		return str.Contains(value);
#else
		return str.Contains(value, StringComparison.Ordinal);
#endif
	}

	/// <summary>
	/// Removes the specified <paramref name="suffix"/> from the current string.
	/// </summary>
	/// <param name="s">The string to remove the suffix from.</param>
	/// <param name="suffix">The suffix to remove.</param>
	/// <returns>The string with the suffix removed.</returns>
	public static string RemoveSuffix(this string s, string suffix)
	{
		Ensure.NotNull(s);
		Ensure.NotNull(suffix);

		if (s.Length == 0 || suffix.Length == 0)
		{
			return s;
		}

		int suffixIndex = s.Length - suffix.Length;
		return s.EndsWithOrdinal(suffix) ? s.Substring(0, suffixIndex) : s;
	}

	/// <summary>
	/// Removes the specified <paramref name="prefix"/> from the current string.
	/// </summary>
	/// <param name="s">The string to remove the prefix from.</param>
	/// <param name="prefix">The prefix to remove.</param>
	/// <returns>The string with the prefix removed.</returns>
	public static string RemovePrefix(this string s, string prefix)
	{
		Ensure.NotNull(s);
		Ensure.NotNull(prefix);

		if (s.Length == 0 || prefix.Length == 0)
		{
			return s;
		}

		return s.StartsWithOrdinal(prefix) ? s.Substring(prefix.Length) : s;
	}

	/// <summary>
	/// Replace all occurrences of a string with another string using ordinal comparison.
	/// </summary>
	/// <param name="s">The string to search in.</param>
	/// <param name="oldValue">The string to replace.</param>
	/// <param name="newValue">The string to replace with.</param>
	/// <returns></returns>
	public static string ReplaceOrdinal(this string s, string oldValue, string newValue)
	{
		Ensure.NotNull(s);
		Ensure.NotNull(oldValue);
		Ensure.NotNull(newValue);

		if (s.Length == 0 || oldValue.Length == 0)
		{
			return s;
		}

#if NETSTANDARD2_0
		return s.Replace(oldValue, newValue);
#else
		return s.Replace(oldValue, newValue, StringComparison.Ordinal);
#endif
	}

	private static Regex LineEndingRegexUnix { get; } = new(@"(?<!\r)\n", RegexOptions.Compiled);
	private static Regex LineEndingRegexWindows { get; } = new(@"\r\n", RegexOptions.Compiled);
	private static Regex LineEndingRegexMac { get; } = new(@"\r(?!\n)", RegexOptions.Compiled);

	/// <summary>
	/// Determines the line ending style of the specified string.
	/// </summary>
	/// <param name="input">The string to analyze.</param>
	/// <returns>
	/// A <see cref="LineEndingStyle"/> value indicating the type of line endings used in the string.
	/// Returns <see cref="LineEndingStyle.Mixed"/> if multiple types of line endings are found.
	/// </returns>
	/// <exception cref="ArgumentNullException">Thrown when the input string is null.</exception>
	[System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0046:Convert to conditional expression", Justification = "Terneries here wouldnt be great")]
	public static LineEndingStyle DetermineLineEndings(this string input)
	{
		Ensure.NotNull(input);

		if (input.Length == 0)
		{
			return LineEndingStyle.None;
		}

		bool hasUnix = LineEndingRegexUnix.IsMatch(input);
		bool hasWindows = LineEndingRegexWindows.IsMatch(input);
		bool hasMac = LineEndingRegexMac.IsMatch(input);

		if (hasUnix && hasWindows && hasMac)
		{
			return LineEndingStyle.Mixed;
		}
		else if (hasUnix && hasWindows)
		{
			return LineEndingStyle.Mixed;
		}
		else if (hasUnix && hasMac)
		{
			return LineEndingStyle.Mixed;
		}
		else if (hasWindows && hasMac)
		{
			return LineEndingStyle.Mixed;
		}
		else if (hasUnix)
		{
			return LineEndingStyle.Unix;
		}
		else if (hasWindows)
		{
			return LineEndingStyle.Windows;
		}
		else if (hasMac)
		{
			return LineEndingStyle.Mac;
		}
		else
		{
			return LineEndingStyle.None;
		}
	}

	/// <summary>
	/// Normalizes the line endings in the specified string to the specified style.
	/// </summary>
	/// <param name="s">The string to normalize.</param>
	/// <param name="style">The style of line endings to normalize to.</param>
	/// <returns>The string with normalized line endings.</returns>
	/// <exception cref="ArgumentNullException">Thrown when the input string is null.</exception>
	/// <exception cref="NotImplementedException">Thrown when an unknown line ending style is specified.</exception>
	public static string NormalizeLineEndings(this string s, LineEndingStyle style)
	{
		Ensure.NotNull(s);

		if (s.Length == 0)
		{
			return s;
		}

		string replacement = style switch
		{
			LineEndingStyle.None => "",
			LineEndingStyle.Unix => "\n",
			LineEndingStyle.Windows => "\r\n",
			LineEndingStyle.Mac => "\r",
			LineEndingStyle.Mixed => "\n",
			_ => throw new NotImplementedException("Unknown line ending style."),
		};

		return ReplaceLineEndings(s, replacement);
	}

	// One pass over every kind of line ending, reading "\r\n" as one break and a lone "\r" or "\n" as one
	// break each. Normalizing in several passes lets an earlier pass build a sequence the next one reads
	// differently: under Mac, "\r\n\n" became "\r" + "\n", a new CRLF. This is a plain scan rather than a
	// regex so that no match timeout applies: a timeout covers the whole Replace, so it failed on large input.
	private static string ReplaceLineEndings(string s, string replacement)
	{
		int next = s.IndexOfAny(LineEndingChars);
		if (next < 0)
		{
			return s;
		}

		StringBuilder builder = new(s.Length);
		int start = 0;
		while (next >= 0)
		{
			builder.Append(s, start, next - start);
			builder.Append(replacement);
			start = next + (s[next] == '\r' && next + 1 < s.Length && s[next + 1] == '\n' ? 2 : 1);
			next = start < s.Length ? s.IndexOfAny(LineEndingChars, start) : -1;
		}

		builder.Append(s, start, s.Length - start);
		return builder.ToString();
	}

	private static readonly char[] LineEndingChars = ['\r', '\n'];

	/// <summary>
	/// Performs a best-effort word wrap on word boundaries, given a wrap width and a nominal glyph width.
	/// </summary>
	/// <param name="text">The text to wrap.</param>
	/// <param name="wrapWidth">The width to wrap at, in the same units as <paramref name="nominalGlyphWidth"/> (for example, pixels).</param>
	/// <param name="nominalGlyphWidth">The nominal (assumed uniform) width of a single glyph, in the same units as <paramref name="wrapWidth"/>.</param>
	/// <returns>
	/// The wrapped lines. Existing line breaks (Unix, Windows, or Mac) are honored as forced breaks and blank lines are
	/// preserved, as are the other mandatory breaks: vertical tab, form feed, next line (U+0085), line separator (U+2028)
	/// and paragraph separator (U+2029). Runs of whitespace within a line are collapsed to a single space. The no-break spaces U+00A0, U+2007 and
	/// U+202F are not break points and are kept unchanged. A break may also occur after a visible
	/// hyphen or dash (U+002D, U+2010 hyphen, U+2012 figure dash, U+2013 en dash or U+2014 em dash; not the U+2011
	/// non-breaking hyphen), which stays on the upper line, or at a soft hyphen (<c>­</c>), which renders as a hyphen only when
	/// a break lands there and is otherwise removed. A soft hyphen is only broken at when its rendered hyphen fits on the
	/// upper line; otherwise an earlier break point is used, or, when there is none, the line breaks there without the
	/// hyphen. A zero-width space (U+200B) is a break point that draws nothing: it is removed from the output, takes
	/// no width, and a break there adds no hyphen. Words that still cannot fit are hard-broken as a last resort so that
	/// no line exceeds the computed width.
	/// A hard break never splits a text element (a user-perceived character): a surrogate pair, a base letter and its
	/// combining marks, an emoji and its skin-tone modifier, or a zero-width joiner sequence stay on one line. Widths
	/// are still counted in UTF-16 code units, so when a single text element is wider than the line it overhangs it.
	/// </returns>
	/// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
	/// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="wrapWidth"/> or <paramref name="nominalGlyphWidth"/> is not greater than zero.</exception>
	public static IEnumerable<string> NominalWordWrap(this string text, float wrapWidth, float nominalGlyphWidth)
	{
		Ensure.NotNull(text);

		// NaN fails every comparison, so it has to be rejected explicitly.
		if (float.IsNaN(wrapWidth) || wrapWidth <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(wrapWidth), wrapWidth, "Wrap width must be greater than zero.");
		}

		if (float.IsNaN(nominalGlyphWidth) || nominalGlyphWidth <= 0)
		{
			throw new ArgumentOutOfRangeException(nameof(nominalGlyphWidth), nominalGlyphWidth, "Nominal glyph width must be greater than zero.");
		}

		if (text.Length == 0)
		{
			return [];
		}

		// A width of exactly n glyphs often divides to n - ε, because values like 0.7f are not exact in binary, so
		// flooring the raw quotient wraps one character early. A small relative tolerance absorbs that error without
		// rounding up a width that falls genuinely short of the next glyph. The tolerance is capped below half a glyph:
		// uncapped, raw * 1e-6 reaches a whole glyph once raw is 1,000,000, and an exact width then rounds up by one.
		double raw = (double)wrapWidth / nominalGlyphWidth;
		double tolerance = Math.Min(raw * 1e-6, MaxGlyphRoundingTolerance);

		// Clamp before casting: float-to-int conversion does not saturate before .NET 9, so an infinite or huge ratio
		// would otherwise become int.MinValue and wrap one character per line.
		double ratio = Math.Floor(raw + tolerance);
		int maxCharsPerLine = ratio >= int.MaxValue ? int.MaxValue : Math.Max(1, (int)ratio);
		return NominalWordWrapIterator(text, maxCharsPerLine);
	}

	/// <summary>
	/// The most, in glyphs, that <see cref="NominalWordWrap"/> rounds a width up by to absorb floating-point error.
	/// It stays below half a glyph, so a width half a glyph short of n never rounds up to n.
	/// </summary>
	private const double MaxGlyphRoundingTolerance = 0.25;

	/// <summary>
	/// The Unicode soft hyphen (U+00AD): an invisible break opportunity that renders as a hyphen only when a break lands there.
	/// </summary>
	private const char SoftHyphen = '­';

	/// <summary>
	/// The characters that force a line break (Unicode line-break classes BK and NL in UAX #14) once CR and CRLF have been
	/// normalized to LF: line feed, vertical tab, form feed, next line (U+0085), line separator (U+2028) and paragraph
	/// separator (U+2029).
	/// </summary>
	private static readonly char[] MandatoryLineBreaks = ['\n', '\v', '\f', '\u0085', '\u2028', '\u2029'];

	/// <summary>
	/// The Unicode zero-width space (U+200B): an invisible break opportunity that never renders and takes no width.
	/// </summary>
	private const char ZeroWidthSpace = '\u200B';

	private static IEnumerable<string> NominalWordWrapIterator(string text, int maxCharsPerLine)
	{
		string normalized = text.NormalizeLineEndings(LineEndingStyle.Unix);
		string[] segments = normalized.Split(MandatoryLineBreaks);

		foreach (string segment in segments)
		{
			// A flat list of break-units for the segment: (text, precededBySpace, hyphenWhenBrokenBefore, canBreakBefore).
			List<(string Text, bool GlueSpace, bool HyphenBefore, bool CanBreak)> atoms = BuildAtoms(segment);
			if (atoms.Count == 0)
			{
				// Preserve blank/forced-break lines.
				yield return string.Empty;
				continue;
			}

			StringBuilder line = new();

			// The atoms on the current line after its first, with the line length before each (and its separator), so a
			// break that would not leave room for a rendered hyphen can fall back to an earlier boundary.
			List<(int Index, int StartLength)> lineAtoms = [];

			// Whether the current line is only the hyphen run a hard break cut off the end of a chunk ("self-" at width 4
			// leaves "-"). The boundary after it is not taken, so the line never ends up holding nothing but hyphens.
			bool lineIsHyphenRemainder = false;
			for (int i = 0, next; i < atoms.Count; i = next)
			{
				next = i + 1;
				(string atomText, bool glueSpace, bool hyphenBefore, bool canBreak) = atoms[i];
				bool joinRemainder = lineIsHyphenRemainder && !glueSpace;
				lineIsHyphenRemainder = false;
				if (joinRemainder)
				{
					// The next chunk of the same word continues on the hyphen's line, and is hard-broken from there as usual.
					atomText = line + atomText;
					line.Clear();
					lineAtoms.Clear();
				}

				bool atLineStart = line.Length == 0;
				int separatorLength = (!atLineStart && glueSpace) ? 1 : 0;
				int projectedLength = line.Length + separatorLength + atomText.Length;

				if (!atLineStart && projectedLength > maxCharsPerLine && canBreak)
				{
					// Break before this atom. A soft-hyphen boundary renders the hyphen on the upper line, so it is only
					// taken when the hyphen fits. Otherwise break at the latest earlier boundary that leaves room, and carry
					// the atoms after it down; failing that, break here without the hyphen, as a hard break would.
					if (hyphenBefore && line.Length + 1 > maxCharsPerLine)
					{
						int fallback = lineAtoms.FindLastIndex(a => !atoms[a.Index].HyphenBefore || a.StartLength + 1 <= maxCharsPerLine);
						if (fallback >= 0)
						{
							(int restartIndex, int startLength) = lineAtoms[fallback];
							line.Length = startLength;
							if (atoms[restartIndex].HyphenBefore)
							{
								line.Append('-');
							}

							yield return line.ToString();
							line.Clear();
							lineAtoms.Clear();
							next = restartIndex;
							continue;
						}
					}
					else if (hyphenBefore)
					{
						line.Append('-');
					}

					yield return line.ToString();
					line.Clear();
					lineAtoms.Clear();
					atLineStart = true;
				}
				else if (!atLineStart)
				{
					lineAtoms.Add((i, line.Length));
					if (glueSpace)
					{
						line.Append(' ');
					}

					line.Append(atomText);
					continue;
				}

				// At the start of a fresh line: place the atom, hard-breaking it if it still cannot fit.
				List<string> fullLines = HardBreak(atomText, maxCharsPerLine, out string remaining);
				// When nothing of the same word follows to join a hyphen-only remainder, the last character before the
				// hyphens moves down with them ("self- and" at width 4 gives "sel" / "f-", not "self" / "-").
				bool nextContinuesWord = next < atoms.Count && !atoms[next].GlueSpace;
				remaining = nextContinuesWord ? remaining : PullLastCharacterOntoHyphenRemainder(fullLines, remaining, maxCharsPerLine);
				foreach (string fullLine in fullLines)
				{
					yield return fullLine;
				}

				line.Append(remaining);
				lineIsHyphenRemainder = IsHyphenRemainder(fullLines, remaining);
			}

			if (line.Length > 0)
			{
				yield return line.ToString();
			}
		}
	}

	/// <summary>
	/// Reports whether a character is a visible dash that allows a break after it: the hyphen-minus (U+002D), hyphen
	/// (U+2010), figure dash (U+2012), en dash (U+2013) or em dash (U+2014). The non-breaking hyphen (U+2011) is not one.
	/// </summary>
	/// <param name="ch">The character to test.</param>
	/// <returns>true if a line may break after <paramref name="ch"/>; otherwise, false.</returns>
	private static bool IsBreakAfterDash(char ch) => ch is '-' or '\u2010' or '\u2012' or '\u2013' or '\u2014';

	/// <summary>
	/// Reports whether a hard break left only the hyphen run cut off the end of a chunk ("self-" at width 4 leaves "-").
	/// </summary>
	/// <param name="fullLines">The full lines the hard break cut.</param>
	/// <param name="remaining">The text the hard break left over.</param>
	/// <returns>true if the hard break cut lines and left over nothing but hyphens; otherwise, false.</returns>
	private static bool IsHyphenRemainder(List<string> fullLines, string remaining) =>
		fullLines.Count > 0 && remaining.Length > 0 && remaining.All(IsBreakAfterDash);

	/// <summary>
	/// When a hard break left only hyphens, moves the last text element of the last full line (a whole surrogate pair,
	/// or a letter with its combining marks) onto the front of them, so the remainder is not a line of only hyphens.
	/// </summary>
	/// <remarks>
	/// Nothing moves when the remainder holds more than hyphens, when the result would be wider than a line (at a
	/// width of one, or when the hyphen run already fills the line), when the last full line would be left empty,
	/// or when the character to move is a hyphen itself.
	/// </remarks>
	/// <param name="fullLines">The full lines a hard break cut, whose last line is shortened in place.</param>
	/// <param name="remaining">The hyphen-only text the hard break left over.</param>
	/// <param name="maxCharsPerLine">The line width in characters.</param>
	/// <returns>The remainder, with the moved character in front of it when one moved.</returns>
	private static string PullLastCharacterOntoHyphenRemainder(List<string> fullLines, string remaining, int maxCharsPerLine)
	{
		if (!IsHyphenRemainder(fullLines, remaining))
		{
			return remaining;
		}

		string last = fullLines[^1];
		int[] elementStarts = StringInfo.ParseCombiningCharacters(last);
		int take = last.Length - elementStarts[^1];
		if (last.Length <= take || IsBreakAfterDash(last[^1]) || remaining.Length + take > maxCharsPerLine)
		{
			return remaining;
		}

		fullLines[^1] = last[..^take];
		return last[^take..] + remaining;
	}

	/// <summary>
	/// Cuts text that is wider than a line into full lines, never splitting a text element (a surrogate pair, a letter
	/// and its combining marks, an emoji modifier or a zero-width joiner sequence) or, where a line can hold something
	/// before it, a run of hyphens.
	/// </summary>
	/// <param name="text">The text to place at the start of a line.</param>
	/// <param name="maxCharsPerLine">The line width in characters.</param>
	/// <param name="remaining">The text left over for the last, partly filled line.</param>
	/// <returns>The full lines cut from the start of the text, in order.</returns>
	private static List<string> HardBreak(string text, int maxCharsPerLine, out string remaining)
	{
		List<string> fullLines = [];

		// The index at which each text element starts, in order. A cut may only land on one of these.
		int[] elementStarts = StringInfo.ParseCombiningCharacters(text);

		// Walk an offset through the text rather than re-slicing what is left, so a long token is copied once
		int offset = 0;
		while (text.Length - offset > maxCharsPerLine)
		{
			int cut = maxCharsPerLine;
			int element = Array.BinarySearch(elementStarts, offset + cut);
			if (element < 0)
			{
				// The cut lands inside a text element. Move it back to the element's start, or, when the element is the
				// first on the line and so is wider than the line by itself, let the whole element overhang instead.
				int containing = ~element - 1;
				cut = elementStarts[containing] > offset
					? elementStarts[containing] - offset
					: (containing + 1 < elementStarts.Length ? elementStarts[containing + 1] : text.Length) - offset;
			}
			else
			{
				cut = CutBeforeHyphenRun(text, offset, cut);
			}

			fullLines.Add(text.Substring(offset, cut));
			offset += cut;
		}

		remaining = offset == 0 ? text : text.Substring(offset);
		return fullLines;
	}

	/// <summary>
	/// Moves a hard-break cut that would split a run of hyphens, such as a "--" dash, back to the start of the run so
	/// the run moves down whole, unless the run fills the line from its start and there is nothing to cut before.
	/// </summary>
	/// <param name="text">The text being cut.</param>
	/// <param name="offset">Where the current line starts in <paramref name="text"/>.</param>
	/// <param name="cut">The proposed line length; <paramref name="offset"/> + <paramref name="cut"/> is inside the text.</param>
	/// <returns>The line length to cut at.</returns>
	private static int CutBeforeHyphenRun(string text, int offset, int cut)
	{
		if (!IsBreakAfterDash(text[offset + cut - 1]) || !IsBreakAfterDash(text[offset + cut]))
		{
			return cut;
		}

		int runStart = cut - 1;
		while (runStart > 0 && IsBreakAfterDash(text[offset + runStart - 1]))
		{
			runStart--;
		}

		return runStart > 0 ? runStart : cut;
	}

	private static List<(string Text, bool GlueSpace, bool HyphenBefore, bool CanBreak)> BuildAtoms(string segment)
	{
		List<(string Text, bool GlueSpace, bool HyphenBefore, bool CanBreak)> atoms = [];
		foreach (string word in SplitAtBreakingWhiteSpace(segment))
		{
			List<(string Text, bool HyphenBefore)> chunks = ChunkWord(word);
			for (int c = 0; c < chunks.Count; c++)
			{
				bool isFirstAtomOverall = atoms.Count == 0;
				bool isWordStart = c == 0;

				// (Text, GlueSpace, HyphenBefore, CanBreak) — positional to satisfy the target tuple element names.
				atoms.Add((
					chunks[c].Text,
					isWordStart && !isFirstAtomOverall,
					chunks[c].HyphenBefore,
					!isFirstAtomOverall));
			}
		}

		return atoms;
	}

	/// <summary>
	/// Splits a segment into words at whitespace that allows a line break, dropping empty entries.
	/// The no-break spaces U+00A0, U+2007 and U+202F are whitespace but forbid a break, so they stay inside their word.
	/// </summary>
	private static List<string> SplitAtBreakingWhiteSpace(string segment)
	{
		List<string> words = [];
		int start = -1;
		for (int i = 0; i < segment.Length; i++)
		{
			char ch = segment[i];
			bool breaking = char.IsWhiteSpace(ch) && ch is not '\u00A0' and not '\u2007' and not '\u202F';
			if (breaking)
			{
				if (start >= 0)
				{
					words.Add(segment.Substring(start, i - start));
					start = -1;
				}
			}
			else if (start < 0)
			{
				start = i;
			}
		}

		if (start >= 0)
		{
			words.Add(segment.Substring(start));
		}

		return words;
	}

	private static List<(string Text, bool HyphenBefore)> ChunkWord(string word)
	{
		// Split a whitespace-delimited word into break-units at hyphenation opportunities:
		// after a visible hyphen (kept on the left chunk), at a soft hyphen (removed unless a break lands there), or at
		// a zero-width space (always removed, and never drawn as a hyphen).
		// A visible hyphen is a break opportunity only when it ends its run of hyphens and some other character
		// comes before it in the word, so "--" stays together and "-5" or "--force" is never split after the dash.
		List<(string Text, bool HyphenBefore)> chunks = [];
		StringBuilder current = new();
		bool hyphenBefore = false;
		bool seenNonHyphen = false;

		for (int i = 0; i < word.Length; i++)
		{
			char ch = word[i];
			if (ch == ZeroWidthSpace)
			{
				// Close the current chunk so a plain break may land here. With nothing pending, the boundary already
				// exists (or the word has not started), so the character is simply dropped.
				if (current.Length > 0)
				{
					chunks.Add((current.ToString(), hyphenBefore));
					current.Clear();
					hyphenBefore = false;
				}

				// The next segment starts like a new word, so a dash right after the zero-width space is word-initial.
				seenNonHyphen = false;
				continue;
			}

			if (ch == SoftHyphen)
			{
				if (current.Length > 0)
				{
					// A visible hyphen that did not end the chunk (a leading "--" before a soft hyphen) already shows at a break here.
					bool endsInHyphen = IsBreakAfterDash(current[^1]);
					chunks.Add((current.ToString(), hyphenBefore));
					current.Clear();
					hyphenBefore = !endsInHyphen;
				}
				else if (chunks.Count > 0 && !IsBreakAfterDash(chunks[^1].Text[^1]))
				{
					// Consecutive soft hyphens: keep marking the next chunk as hyphenated when broken.
					// A soft hyphen straight after a visible hyphen adds nothing: the visible hyphen already
					// ends the previous chunk, so a break there must not render a second one.
					hyphenBefore = true;
				}

				continue;
			}

			if (IsBreakAfterDash(ch) && current.Length == 0 && hyphenBefore)
			{
				// A visible hyphen straight after a soft hyphen: the visible one wins, as in the mirror case above.
				// Reopen the chunk the soft hyphen closed, so the hyphen (and any run it starts) ends that chunk instead
				// of starting a new one that a break would draw as a second hyphen.
				current.Append(chunks[^1].Text);
				hyphenBefore = chunks[^1].HyphenBefore;
				chunks.RemoveAt(chunks.Count - 1);
			}

			current.Append(ch);
			if (!IsBreakAfterDash(ch))
			{
				seenNonHyphen = true;
			}
			else if (seenNonHyphen && (i + 1 >= word.Length || !IsBreakAfterDash(word[i + 1])))
			{
				chunks.Add((current.ToString(), hyphenBefore));
				current.Clear();
				hyphenBefore = false;
			}
		}

		if (current.Length > 0)
		{
			chunks.Add((current.ToString(), hyphenBefore));
		}

		return chunks;
	}
}

/// <summary>
/// Specifies the different styles of line endings.
/// </summary>
/// <remarks>
/// This enumeration is used to identify and normalize line endings in strings.
/// </remarks>
public enum LineEndingStyle
{
	/// <summary>
	/// No line endings.
	/// </summary>
	None,
	/// <summary>
	/// Unix-style line endings (\n).
	/// </summary>
	Unix,
	/// <summary>
	/// Windows-style line endings (\r\n).
	/// </summary>
	Windows,
	/// <summary>
	/// Mac-style line endings (\r).
	/// </summary>
	Mac,
	/// <summary>
	/// Mixed line endings.
	/// </summary>
	Mixed,
}

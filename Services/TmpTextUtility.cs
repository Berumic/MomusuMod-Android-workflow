#if !ANDROID
using TMPro;
#endif

namespace MonsterMusumeTDMod.Services;

/// <summary>
/// Safe reader for <see cref="TMP_Text.text"/> that works around a Unity TextMeshPro 3.0.6 bug:
/// when a component is updated via <c>SetCharArray</c> or formatted <c>SetText</c> (e.g. the game's
/// <c>cTextUtl.SetText</c>), TMP writes the characters into <c>m_TextBackingArray</c> and sets
/// <c>m_IsTextBackingStringDirty = true</c> without updating <c>m_text</c>. The first call to
/// <c>get_text()</c> returns <c>InternalTextBackingArrayToString()</c> and clears
/// <c>m_IsTextBackingStringDirty</c> to <c>false</c> WITHOUT copying the result into <c>m_text</c>,
/// so any second read of <c>.text</c> (such as <c>cAttemptAllAtOnceWindow.OnDecideButton</c>
/// parsing <c>m_useTicket.text</c>) receives the stale prefab placeholder (e.g. "9999") and triggers
/// server HTTP 422 errors.
/// </summary>
internal static class TmpTextUtility
{
    internal static string ReadText(TMP_Text text)
    {
        if (text == null)
            return null;

        if (!text.m_IsTextBackingStringDirty)
            return text.text;

        var current = text.text;
        text.m_text = current;
        return current;
    }
}

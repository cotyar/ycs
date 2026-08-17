// ------------------------------------------------------------------------------
//  <copyright company="Microsoft Corporation">
//      Copyright (c) Microsoft Corporation.  All rights reserved.
//  </copyright>
// ------------------------------------------------------------------------------

namespace Ycs
{
    /// <summary>
    /// XML shared-type accessors for <see cref="YDoc"/>.
    /// </summary>
    /// <remarks>
    /// NOTE: in this checkout 'YDoc' is declared as a plain (non-'partial') class, so these can't be
    /// added as a 'partial' extension of it without editing 'YDoc.cs' itself, which is out of scope
    /// for this change (out of file ownership). 'YDoc.Get&lt;T&gt;' is already public, so these are
    /// extension methods that call straight through to it -- call syntax for consumers is identical
    /// ('doc.GetXmlFragment("name")').
    /// </remarks>
    public static class YDocXmlExtensions
    {
        public static YXmlFragment GetXmlFragment(this YDoc doc, string name = "")
        {
            return doc.Get<YXmlFragment>(name);
        }

        public static YXmlElement GetXmlElement(this YDoc doc, string name = "")
        {
            return doc.Get<YXmlElement>(name);
        }

        public static YXmlText GetXmlText(this YDoc doc, string name = "")
        {
            return doc.Get<YXmlText>(name);
        }
    }
}

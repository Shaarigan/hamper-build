// Licensed to Schroedinger Entertainment (SOE) under the terms of the AGPLv3
// Licensed to you by SOE under the terms of the AGPLv3 or another OSI-approved license 

using System.Runtime.CompilerServices;
using System.Text;
using Soe.Collections.Embedded;
using Soe.Parsing;
using Soe.Pooling;
using Soe.Unicode;

namespace Soe.Build.SharpLang
{
    /// <summary>
    /// A stream reader specialized to process C-Sharp code into parser tokens
    /// </summary>
    #if EXPORT_HAMPER_BUILD_SHARPLANG
    public
    #else
    internal
    #endif
    partial class TokenReader<Source> : TrackedTokenReader<SharpToken, Source>, ITextProvider<TextBuffer>
        where Source : struct, IStreamSource
    {
        private TextBuffer buffer;

        private EmbeddedList<string, PoolArray<string>> errors;
        /// <summary>
        /// Gets a collection of error messages appeared while parsing JSON
        /// </summary>
        public ReadOnlySpan<string> Errors
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return errors.AsSpan(); }
        }
        
        /// <inheritdoc/>
        protected override bool AutoAdvanceCaret
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            get { return true; }
        }
        
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public TokenReader(Source source)
            : base(source)
        {
            this.buffer = new TextBuffer(StringBuilderPool.Shared.Rent());
            this.errors = new EmbeddedList<string, PoolArray<string>>();
        }
        
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Initialize(Source source)
        {
            base.Initialize(source);
            this.buffer.Clear(true);
            this.errors.Clear();
        }
        
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public override void Dispose()
        {
            errors.Dispose();
            StringBuilderPool.Shared.Return(buffer.Buffer);
            buffer = default;
        }

        /// <inheritdoc/>
        protected override bool HandleLineBreak(Char32 current, out int length)
        {
            switch (current)
            {
                #region NEXT LINE (NEL)
                case (UInt32)Scripting.LineBreak.NextLine:
                #endregion
                
                #region LINE SEPARATOR (\u2028)
                case (UInt32)Scripting.LineBreak.LineSeparator:
                #endregion
                
                #region PARAGRAPH SEPARATOR (\u2029)
                case (UInt32)Scripting.LineBreak.ParagraphSeparator:
                #endregion
                
                #region LINE FEED (LF) \n
                case (UInt32)Scripting.LineBreak.LineFeed:
                {
                    length = Slice;
                    return true;
                }
                #endregion
                
                #region CARRIAGE RETURN (CR) \r
                case (UInt32)Scripting.LineBreak.CarriageReturn:
                {
                    length = Slice;
                    if (Fetch() == Scripting.LineBreak.LineFeed)
                    {
                        StreamBuffer[length] = Scripting.WhiteSpace.Space;
                        length = Slice;
                    }
                    return true;
                }
                #endregion
                
                #region Anything else
                default:
                {
                    length = 0;
                    return false;
                }
                #endregion
            }
        }
        
        public new bool Read()
        {
            switch (base.Read())
            {
                default: return false;
            }
        }
        
        #region ITextProvider Members
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        TextSource<TextBuffer> ITextProvider<TextBuffer>.GetSource(int startIndex, int length)
        {
            return new TextSource<TextBuffer>(ref buffer, startIndex, length);
        }
        #endregion
    }
}
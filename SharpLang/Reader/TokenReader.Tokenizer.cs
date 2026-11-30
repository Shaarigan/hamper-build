// Licensed to Schroedinger Entertainment (SOE) under the terms of the AGPLv3
// Licensed to you by SOE under the terms of the AGPLv3 or another OSI-approved license 

using Soe.Parsing;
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
    partial class TokenReader<Source>
    {
        protected override bool TryRead(out SharpToken token)
        {
            Trim();
            
            TextPointer start = Advance();
            if (ReadTerminalSymbol(out token))
            {
                
            }
            else if (token == SharpToken.SingleLineComment || token == SharpToken.MultiLineComment)
            {
                
            }
            else if (token == SharpToken.Identifier)
            {
                goto Identifier;
            }
            else if (Caret.Column <= 1 && ReadPreprocessorDirective(out token))
            {
                
            }
            switch (StreamBuffer.Peek())
            {
                case (UInt32)Scripting.Punctuation.CommercialAt:
                {
                    switch (StreamBuffer.Peek(1))
                    {
                        #region Escaped-String @"...*"
                        case (UInt32)Scripting.Punctuation.QuotationMark:
                            {
                                goto Error;
                            }
                        #endregion
                        
                        #region Verbatim identifier @[_[a-z][A-z][0-9]*
                        default: if (IsIdentifierChar(StreamBuffer.Peek()))
                            {
                                buffer.Append(StreamBuffer.GetNext());
                                buffer.Append(StreamBuffer.GetNext());
                                goto Identifier;
                            }
                            else goto Error;
                        #endregion
                    }
                    
                Error:
                    goto default;
                }
                    
                case (UInt32)Scripting.Punctuation.DollarSign:
                {
                    switch (StreamBuffer.Peek(1))
                    {
                        #region Interpolated-String $"...*"
                        case (UInt32)Scripting.Punctuation.QuotationMark:
                        {
                            goto Error;
                        }
                        #endregion
                        
                        #region Interpolated-Escaped-String $@"...*"
                        case (UInt32)Scripting.Punctuation.CommercialAt: if (StreamBuffer.Peek(2) == Scripting.Punctuation.QuotationMark)
                            {
                                goto Error;
                            }
                            else goto Error;
                        #endregion
                    }
                    
                Error:
                    goto default;
                }
                    
                #region Identifier [_[a-z][A-z][_[a-z][A-z][0-9]]*
                case (UInt32)Scripting.Punctuation.LowLine: goto Identifier;
                #endregion
                    
                #region Anything else
                default:
                    {
                        Char32 current = StreamBuffer.GetNext();
                        buffer.Append(current);

                        if (!IsIdentifierChar(current, false))
                        {
                            token = default;
                            return false;
                        }
                        else goto Identifier;
                    }
                #endregion
            }
            
        Identifier:
            throw new NotImplementedException();
        }
        
        void Trim()
        {
            Char32 c = StreamBuffer.Peek();
            while (c.IsWhiteSpace() || c.IsLineBreak())
            {
                StreamBuffer.Position++;
                c = StreamBuffer.Peek();
            }
        }
    }
}
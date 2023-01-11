using KnowChico.DB.BancoQuestoes;
using System;
using System.Collections.Generic;
using System.Text;

namespace Helpers
{
    public static class EventSignatures
    {
        public delegate void QuestionSelectionChangedEvent(object sender, Questao q);
    }
}

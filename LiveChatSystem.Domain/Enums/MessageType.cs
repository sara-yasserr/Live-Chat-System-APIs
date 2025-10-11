using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LiveChatSystem.Domain.Enums
{
    public enum MessageType
    {
        Text = 0,
        Image = 1,
        Document = 2,
        Voice = 3,
        System = 4
    }
}

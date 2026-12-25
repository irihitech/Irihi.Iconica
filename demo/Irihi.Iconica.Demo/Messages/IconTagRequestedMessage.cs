using Irihi.Iconica.Demo.Models;

namespace Irihi.Iconica.Demo.Messages;

public sealed record IconTagRequestedMessage(string Library, IconInfo Icon, IconTag Tag);

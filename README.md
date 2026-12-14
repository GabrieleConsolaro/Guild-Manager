# GuildManager

[Leggi in italiano](README.it.md)

GuildManager is a guild management game written in C# and played in the terminal. You decide how to spend gold on recruits, which quests to take on, and which available heroes to send. Heroes stay busy until their quests end, and each completed quest brings gold back into the treasury.

GuildManager is still in development. See the [changelog](CHANGELOG.md#english) for what's included in version 1.0.0.

## Why I built it

I built GuildManager to learn how to program and sharpen my C# skills. I took inspiration from the management software that companies use, such as ERP systems, and combined it with my love of video games. The result is a small fantasy game where you manage a guild's treasury, assign heroes, and track quests.

## Run locally

Install the .NET 10 SDK, then run this command from the repository root in an interactive terminal.

```sh
dotnet run --project GuildManager.csproj
```

Use the up and down arrow keys or **W** and **S** to move through the menu. Press **Enter** to select an option.

## How to play

1. Recruit a hero using gold from the guild treasury.
2. Assign an available hero to a quest. Each quest has a duration and a gold reward.
3. Choose **Close the guild for the day** to advance all assigned quests by one day.
4. When a quest finishes, the guild receives the reward and the hero becomes available again.

Use **Check the treasury** to see how much gold the guild has.

## Code highlights

- The generic `ScrollMenu<T>` method handles keyboard navigation for menu entries, heroes, and quests. Each caller supplies a function that formats its entries.
- When a day passes, quests ready to complete are collected first. The guild then processes their rewards and removes the finished quests after the original list has been traversed.

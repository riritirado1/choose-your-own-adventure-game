public class Player
{
    private const int PurseFloor = 5;

    /// <summary>
    /// What a blow that got past the dodge costs at minimum, however much Protection
    /// the Player is wearing. Load-bearing — see the note on TakeDamage.
    /// </summary>
    private const int MinimumLandedDamage = 1;

    private readonly Die _die = new Die();

    public string Name { get; set; } = "";
    public string Race { get; set; } = "";
    public string Occupation { get; set; } = "";

    public int Strength { get; set; }
    public int Agility { get; set; }
    public int HealthPoints { get; set; }
    public int Gold { get; set; }

    public Weapon? Weapon { get; set; }

    /// <summary>Null means unarmored. A Player has at most one Armor.</summary>
    public Armor? Armor { get; set; }

    /// <summary>
    /// Whether the Merchant has enchanted this Player's Weapon. A Weapon is either
    /// enchanted or it is not; there are no degrees.
    ///
    /// A flag rather than an inference from Max Damage, which cannot tell an enchanted
    /// dagger (6 + 5) from an unenchanted long bow (8).
    /// </summary>
    public bool WeaponIsEnchanted { get; set; }

    public void CreateCharacter(Messages messages)
    {
        Race = PromptForRace(messages);
        Name = PromptForName(messages);
        Occupation = PromptForOccupation(messages);

        AssignWeaponByOccupation();

        int strengthModifier = RollStrength(messages);
        RollAgility(messages);
        RollHealthPoints(messages, strengthModifier);
        RollGold(messages);

        PromptForNextAction(messages);
    }

    private string PromptForRace(Messages messages)
    {
        while (true)
        {
            Console.WriteLine(messages.GetMessage("race_prompt"));
            string? input = Console.ReadLine()?.Trim();

            if (messages.IsValidRace(input))
                return messages.NormalizeRace(input!);

            Console.WriteLine(messages.GetMessage("race_invalid"));
        }
    }

    private string PromptForName(Messages messages)
    {
        while (true)
        {
            Console.WriteLine(messages.GetMessage("name_prompt"));
            string? input = Console.ReadLine()?.Trim();

            if (!string.IsNullOrWhiteSpace(input))
                return input;

            Console.WriteLine(messages.GetMessage("name_invalid"));
        }
    }

    private string PromptForOccupation(Messages messages)
    {
        while (true)
        {
            Console.WriteLine(messages.GetMessage("occupation_prompt"));
            string? input = Console.ReadLine()?.Trim();

            if (messages.IsValidOccupation(input))
                return messages.NormalizeOccupation(input!);

            Console.WriteLine(messages.GetMessage("occupation_invalid"));
        }
    }

    private void AssignWeaponByOccupation()
    {
        switch (Occupation.ToLower())
        {
            case "fighter":
                Weapon = new Weapon("long sword", 12, "-)=====>");
                break;
            case "magician":
                Weapon = new Weapon("lightning bolt spell", 12, "zap~~~~~~");
                break;
            case "thief":
                Weapon = new Weapon("dagger", 6, "-)==>");
                break;
            case "archer":
                Weapon = new Weapon("long bow", 8, "}    -->");
                break;
        }
    }

    private int RollStrength(Messages messages)
    {
        PromptRoll(messages.GetMessage("roll_strength"), messages);
        Strength = _die.Roll(20);

        int modifier = _die.Roll(4);

        if (Race == "Halfling")
        {
            Strength -= modifier;
            return -modifier;
        }

        Strength += modifier;
        return modifier;
    }

    private void RollAgility(Messages messages)
    {
        PromptRoll(messages.GetMessage("roll_agility"), messages);
        Agility = _die.Roll(20);

        if (Race == "Halfling" || Race == "Elf")
            Agility += _die.Roll(4);
    }

    private void RollHealthPoints(Messages messages, int strengthModifier)
    {
        PromptRoll(messages.GetMessage("roll_health"), messages);
        HealthPoints = _die.Roll(20) + strengthModifier;
    }

    private void RollGold(Messages messages)
    {
        PromptRoll(messages.GetMessage("roll_gold"), messages);
        Gold = RollPurse();
    }

    /// <summary>
    /// Rolls a Purse: a twenty-sided die plus a floor of 5, giving 6 to 25 gold.
    ///
    /// The floor is load-bearing and must not be dropped — see ADR-0002, which explains
    /// what breaks without it.
    ///
    /// Kept separate from RollGold, and public, because that one prompts on the console
    /// and so cannot be driven from a test. Note that this is a third seam: the merchant
    /// spec named two (Merchant and TakeDamage) and said they were "deliberately kept to
    /// two". This one is here because ticket 03 asks for the 6-25 range to be verified,
    /// which nothing else in the class can reach.
    /// </summary>
    public int RollPurse()
    {
        return _die.Roll(20) + PurseFloor;
    }

    private void PromptForNextAction(Messages messages)
    {
        while (true)
        {
            Console.WriteLine(messages.GetMessage("next_action"));
            string? input = Console.ReadLine()?.Trim();

            if (input == "1")
                DisplayStats(messages);
            else if (input == "2")
                return;
            else
                Console.WriteLine(messages.GetMessage("invalid"));
        }
    }

    public void DisplayStats(Messages messages)
    {
        Console.WriteLine(messages.GetMessage("stats_header"));
        Console.WriteLine(messages.GetMessage("stats_name") + Name);
        Console.WriteLine(messages.GetMessage("stats_race") + messages.TranslateRaceForDisplay(Race));
        Console.WriteLine(messages.GetMessage("stats_occupation") + messages.TranslateOccupationForDisplay(Occupation));
        Console.WriteLine(messages.GetMessage("stats_strength") + Strength);
        Console.WriteLine(messages.GetMessage("stats_agility") + Agility);
        Console.WriteLine(messages.GetMessage("stats_health") + HealthPoints);
        Console.WriteLine(messages.GetMessage("stats_gold") + Gold);

        if (Weapon != null)
        {
            Console.WriteLine(messages.GetMessage("stats_weapon") + DisplayWeaponName(messages));
            Console.WriteLine(messages.GetMessage("stats_damage") + Weapon.MaxDamage);
        }

        if (Armor != null)
        {
            Console.WriteLine(messages.GetMessage("stats_armor") + messages.GetMessage("armor_name"));
            Console.WriteLine(messages.GetMessage("stats_protection") + Armor.Protection);
        }
    }

    /// <summary>
    /// This Player's Weapon as it should read on screen: the translated weapon name,
    /// wrapped in the language's enchanted-weapon format string once the Merchant has
    /// enchanted it.
    ///
    /// A format string rather than a translated "Enchanted " prefix, because Spanish,
    /// French, and Italian place the adjective after the noun — see ADR-0002.
    ///
    /// The one place the enchanted name is built, so that the character stats display,
    /// the combat stats display, and the attack narration cannot drift apart.
    /// </summary>
    /// <returns>An empty string for a Player with no Weapon, which has no name to show.</returns>
    public string DisplayWeaponName(Messages messages)
    {
        if (Weapon == null)
            return "";

        string translated = messages.TranslateWeaponForDisplay(Weapon.Type);

        if (!WeaponIsEnchanted)
            return translated;

        return string.Format(messages.GetMessage("enchanted_weapon_format"), translated);
    }

    public int RollAttack()
    {
        return _die.Roll(20);
    }

    public bool AttackHits(int attackRoll)
    {
        return attackRoll <= Strength;
    }

    public int RollDamage()
    {
        if (Weapon == null)
            return 0;

        return _die.Roll(Weapon.MaxDamage);
    }

    /// <summary>
    /// Applies an already-rolled amount of damage to this Player's Health Points:
    /// subtracts Protection if the Player is armored, floors a landed blow at
    /// <see cref="MinimumLandedDamage"/>, then clamps Health Points at zero so they
    /// never go negative.
    ///
    /// The single place damage lands on a Player. Damage is passed in rather than
    /// rolled here, which keeps this deterministic and testable — the dice cannot be
    /// controlled from a test.
    ///
    /// The floor is the most important line in the merchant feature. Without it, a
    /// Protection value at or above the Dragon's Max Damage of 12 makes the Dragon
    /// mathematically incapable of hurting the Player, and the game unloseable. It is
    /// an explicit floor rather than an accident of the Protection value we happened
    /// to price the Armor at — see ADR-0002. Do not simplify it away.
    ///
    /// ADR-0002 puts Protection and the floor on an Armor.Reduce method, but the
    /// merchant spec deliberately overrode that and made this the seam, to keep Armor
    /// a pure data class matching Weapon. The ADR has not been amended, so trust the
    /// spec here.
    /// </summary>
    /// <param name="rawDamage">Damage that has already passed the dodge check.</param>
    /// <returns>
    /// The damage actually dealt, so the caller can narrate what the Armor absorbed.
    /// </returns>
    public int TakeDamage(int rawDamage)
    {
        int damage = rawDamage;

        // Guarded on rawDamage rather than applied unconditionally: no blow landed
        // means nothing for the Armor to blunt, and nothing for the floor to invent.
        if (Armor != null && rawDamage > 0)
            damage = Math.Max(MinimumLandedDamage, rawDamage - Armor.Protection);

        HealthPoints -= damage;

        if (HealthPoints < 0)
            HealthPoints = 0;

        return damage;
    }

    public string Attack(Dragon dragon, Messages messages)
    {
        if (Weapon == null)
            return "You have no weapon to attack with.";

        var output = new List<string>();

        output.Add(string.Format(
            messages.GetMessage("player_attack_intro"),
            messages.TranslateOccupationForDisplay(Occupation),
            DisplayWeaponName(messages)
        ));

        // If this fails to compile, change AsciiArt to whatever exists in Weapon.cs
        output.Add(Weapon.AsciiArt);

        int attackRoll = RollAttack();

        // MISS
        if (!AttackHits(attackRoll))
        {
            output.Add(string.Format(messages.GetMessage("player_missed_dragon"), dragon.Name));
            return string.Join(Environment.NewLine, output);
        }

        output.Add(string.Format(messages.GetMessage("player_hit_dragon"), dragon.Name));

        int defenseRoll = _die.Roll(20);

        // DEFENSE
        if (defenseRoll <= dragon.Agility)
        {
            output.Add(string.Format(messages.GetMessage("dragon_defended_player_attack"), dragon.Name));
            output.Add(string.Format(
                dragon.GetRandomDefenseTaunt(messages),
                messages.TranslateRaceForDisplay(Race)
            ));
            return string.Join(Environment.NewLine, output);
        }

        // DAMAGE
        int damage = RollDamage();
        dragon.HealthPoints -= damage;

        output.Add(string.Format(messages.GetMessage("player_damage_dealt"), damage));
        output.Add(string.Format(messages.GetMessage("dragon_health_now"), dragon.Name, dragon.HealthPoints));

        // END
        if (dragon.HealthPoints <= 0)
            output.Add(messages.GetMessage("dragon_defeated_narrative"));
        else
            output.Add(dragon.GetRandomDamageReply(messages));

        return string.Join(Environment.NewLine, output);
    }

    private void PromptRoll(string prompt, Messages messages)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine()?.Trim().ToLower();

            if (input == "roll")
                return;

            Console.WriteLine(messages.GetMessage("roll_invalid"));
        }
    }
}
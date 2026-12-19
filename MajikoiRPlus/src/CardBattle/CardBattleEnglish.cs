using System.Collections.Generic;

namespace MajikoiRPlus.CardBattle;

public static class CardBattleEnglish
{
    private const string GotStart = "【";
    private const string GotEnd = "】を入手しました！";

    public static string? Find(string japanese)
    {
        if (Lines.TryGetValue(japanese, out string? english)) return english;
        return japanese.StartsWith(GotStart, System.StringComparison.Ordinal) && japanese.EndsWith(GotEnd, System.StringComparison.Ordinal) ? NewCard(japanese) : null;
    }

    private static string? NewCard(string japanese)
    {
        string card = japanese.Substring(GotStart.Length, japanese.Length - GotStart.Length - GotEnd.Length);
        int open = card.IndexOf('（'), close = card.IndexOf('）');
        if (open < 0 || close < open) return null;
        string name = card.Substring(0, open), kind = card.Substring(open + 1, close - open - 1);
        int stars = 0;
        foreach (char c in card) if (c == '★') stars++;
        string who = Names.TryGetValue(name, out string? found) ? found : name;
        string suit = Suits.TryGetValue(kind, out string? known) ? known : kind;
        return "You got " + who + " (" + suit + " " + new string('★', stars) + ")!";
    }

    private static readonly Dictionary<string, string> Suits = new()
    {
        ["天"] = "Heaven", ["地"] = "Earth", ["人"] = "Human", ["鬼"] = "Oni",
    };

    private static readonly Dictionary<string, string> Names = new()
    {
        ["百代"] = "Momoyo", ["一子"] = "Kazuko", ["京"] = "Miyako", ["由紀江"] = "Yukie", ["クリス"] = "Chris",
        ["真与"] = "Mayo", ["千花"] = "Chika", ["梅子"] = "Umeko", ["翔一"] = "Shoichi", ["岳人"] = "Gakuto",
        ["卓也"] = "Takuya", ["忠勝"] = "Tadakatsu", ["育郎"] = "Ikuro", ["スグル"] = "Suguru", ["満"] = "Mitsuru",
        ["巨人"] = "Kyojin", ["英雄"] = "Hideo", ["あずみ"] = "Azumi", ["準"] = "Jun", ["冬馬"] = "Touma",
        ["小雪"] = "Koyuki", ["クッキー"] = "Cookie", ["鉄心"] = "Tesshin", ["亜巳"] = "Ami", ["辰子"] = "Tatsuko",
        ["竜兵"] = "Ryuuhei", ["天使"] = "Angel", ["マルギッテ"] = "Margit", ["クッキー２"] = "Cookie 2", ["心"] = "Kokoro",
        ["伊予"] = "Iyo", ["釈迦堂"] = "Shakado", ["揚羽"] = "Ageha", ["デニーロ"] = "Deniro", ["クッキー３"] = "Cookie 3",
        ["大和"] = "Yamato",
    };

    private static readonly Dictionary<string, string> Lines = new()
    {
        ["【ＰＬＡＹＥＲ　ＴＵＲＮ】"] = "YOUR TURN",
        ["【ＥＮＥＭＹ　ＴＵＲＮ】"] = "ENEMY TURN",
        ["スコア集計中（レア度加算）…"] = "Adding up the score, stars included...",
        ["スコア集計中…"] = "Adding up the score...",
        ["対戦を破棄して川神大戦タイトルへ戻りますか？"] = "Give up this battle and go back to the title screen?",
        ["対戦へ戻る"] = "Keep playing",
        ["川神大戦タイトルへ戻る"] = "Back to the title screen",
        ["続けて対戦をしますか？"] = "Play another battle?",
        ["引き続き対戦をする"] = "Play again",

        ["●特殊ルール"] = "● Special rule",
        ["このモードでは、特殊ルールとして盤面にカードを置き終わった時点で"] = "On this difficulty, every card still standing on the board at the end",
        ["盤上に残っているカードのレア度によるボーナスポイントが加算されます。"] = "earns its side bonus points for its stars.",
        ["つまり、カード配置時点で陣地を多く取得していても、レア度の高い相手"] = "So even if you hold more ground, you can still lose the battle",
        ["カードが盤上に残っていた場合、勝敗は分からなくなります。"] = "if the enemy has strong cards left on the board.",
        ["レア度は１～４まであり、そのレア度がそのまま加算される形になります。"] = "Cards have 1 to 4 stars, and each star is worth one point.",
        ["陣地を多く奪うか、相手のカードを撃退するか、状況に応じて戦略を決め"] = "Grab as much ground as you can, or go after the enemy's cards:",
        ["てゲームを進めてください。"] = "look at the board and pick your strategy.",

        ["●ヒント①：カード収集"] = "● Hint 1: Collecting cards",
        ["プレイヤーが使用できるカードは「カード一覧」に表示されているカード"] = "You can only use the cards shown in your Card List. They make up",
        ["のみでその一覧をデッキとして、プレイ時にそこからカードが配られる形"] = "your deck, and your hand is dealt from it during a battle.",
        ["になります。一方、ＣＰＵは、難易度、大戦の勝利数などによって、プレ"] = "The computer is different. Depending on the difficulty and on how",
        ["イヤーの所持している以上のカードを使用してくるようになります。"] = "many battles you have won, it can use cards you don't have yet.",
        ["プレイヤーが、自分のデッキを増やすためには、大戦の勝利で増える場合"] = "Winning battles adds some new cards to your deck. The rarer ones",
        ["もありますがレア度の高い物はＣＰＵとの大戦で、欲しいカードを撃退し"] = "you have to take from the computer: knock out the card you want,",
        ["た上で、その大戦に勝つ必要があります。"] = "then go on to win that battle.",
        ["撃退し入手したカードは「カード一覧」に追加されていきますので、ぜひ"] = "Every card you take is added to your Card List.",
        ["全てを集めて最強のデッキを組んでみてください。"] = "Try to collect them all and build the strongest deck!",

        ["●ヒント②：鬼属性"] = "● Hint 2: Oni cards",
        ["ある条件を満たした際に入手できる最高レア度の「鬼」属性のカードは、"] = "Oni cards (鬼) have the most stars and only appear once you meet",
        ["他の３属性全てを撃退可能であり、また射程も最も広い最強カードです。"] = "certain conditions. They beat the other three suits and reach furthest.",
        ["射程の広さと最強の属性故に、手に入れるのが難しいカードですが、"] = "That reach and that strength make them very hard to take,",
        ["とある方法でのみ、鬼のカードを撃退することが可能です。"] = "but there is exactly one way to knock out an Oni card.",

        ["●ヒント③：特殊カード"] = "● Hint 3: Special cards",
        ["最高レア度４のカードの中には、鬼属性以外のカードも存在します。"] = "Not every four-star card is an Oni card.",
        ["こちらのカードは、射程が特殊で、相手の射程を上書きしたり、属性"] = "Special cards have an unusual range. They can't take over enemy",
        ["によって相手のカードを撃退する力はありませんが、代わりに"] = "ground or knock out enemy cards with their suit.",
        ["『自分の射程によって相手の射程を打ち消す』効果があります。"] = "Instead, their range cancels out the enemy's range.",
        ["つまり、射程同士のぶつかり合いで、射程が消滅し、ＣＰＵが確保し"] = "When the two ranges meet, both disappear, and ground the computer",
        ["ていた陣地を白紙に戻すことが可能となり、射程同士の取り合いでは"] = "had claimed becomes empty again. That lets you do something a",
        ["不可能である『新たなカードの配置』が可能になります。"] = "normal fight over ground never does: put a new card there.",

        ["●ヒント④：鬼退治"] = "● Hint 4: Slaying the Oni",
        ["レア度４の特殊カードの効果は、射程の消滅だけではありません。"] = "Cancelling ranges isn't all a four-star special card can do.",
        ["この効果を使用して、鬼属性の射程を打ち消した場合、その場は特殊な場"] = "Use it on the range of an Oni card, and that spot turns into",
        ["となり、その場に改めて置いたカードの射程でならば、どの属性であるか"] = "a special one. Any card you then place there can knock out",
        ["に関わらず、鬼属性のカードを撃退することが可能になります。"] = "the Oni card if it is in range, whatever its suit.",
    };
}

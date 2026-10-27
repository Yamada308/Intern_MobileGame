public static class CategoryUtil
{
    // ’…‚¹‘Ö‚¦‚Ìu˜gv‚ğ•Ô‚·(talkHead ‚Í“ª‚Ì˜gA‚Ì‚æ‚¤‚É)
    public static ItemCategory ToSlot(ItemCategory c)
    {
        switch (c)
        {
            case ItemCategory.talkHead: return ItemCategory.Headpiece;
            case ItemCategory.talkPants: return ItemCategory.Pants;
            case ItemCategory.talkCloth: return ItemCategory.Clothes;
            default: return c;
        }
    }
}
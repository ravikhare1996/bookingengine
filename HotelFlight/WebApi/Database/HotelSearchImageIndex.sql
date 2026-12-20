-- Supports city search image joins and deterministic thumbnail ordering.
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID('HMS.HotelImages') AND name = 'IX_HotelImages_HotelCode_SortOrder_Id')
    CREATE INDEX IX_HotelImages_HotelCode_SortOrder_Id
    ON HMS.HotelImages (HotelCode, SortOrder, Id);

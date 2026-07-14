CREATE TABLE venues (
    id             UUID PRIMARY KEY,
    name           VARCHAR(255) NOT NULL,
    description    TEXT NOT NULL DEFAULT '',
    capacity       INTEGER NOT NULL,
    address        VARCHAR(255) NOT NULL,
    city           VARCHAR(255) NOT NULL,
    price_per_hour NUMERIC(10, 2) NOT NULL,
    photos         TEXT[] NOT NULL DEFAULT '{}',
    amenities      TEXT[] NOT NULL DEFAULT '{}',
    is_active      BOOLEAN NOT NULL DEFAULT true,
    owner_id       UUID NOT NULL,
    created_at     TIMESTAMPTZ NOT NULL DEFAULT now(),
    updated_at     TIMESTAMPTZ NOT NULL DEFAULT now()
);

CREATE INDEX idx_venues_city ON venues (city);

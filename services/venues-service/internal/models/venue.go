package models

import (
	"time"

	"github.com/google/uuid"
)

type Venue struct {
	ID           uuid.UUID `json:"id"`
	Name         string    `json:"name"`
	Description  string    `json:"description"`
	Capacity     int       `json:"capacity"`
	Address      string    `json:"address"`
	City         string    `json:"city"`
	PricePerHour float64   `json:"price_per_hour"`
	Photos       []string  `json:"photos"`
	Amenities    []string  `json:"amenities"`
	IsActive     bool      `json:"is_active"`
	OwnerID      uuid.UUID `json:"owner_id"`
	CreatedAt    time.Time `json:"created_at"`
	UpdatedAt    time.Time `json:"updated_at"`
}

type CreateVenueRequest struct {
	Name         string   `json:"name" binding:"required,min=2"`
	Description  string   `json:"description"`
	Capacity     int      `json:"capacity" binding:"required,gt=0"`
	Address      string   `json:"address" binding:"required"`
	City         string   `json:"city" binding:"required"`
	PricePerHour float64  `json:"price_per_hour" binding:"required,gte=0"`
	Photos       []string `json:"photos"`
	Amenities    []string `json:"amenities"`
}

type UpdateVenueRequest struct {
	Name         string   `json:"name" binding:"required,min=2"`
	Description  string   `json:"description"`
	Capacity     int      `json:"capacity" binding:"required,gt=0"`
	Address      string   `json:"address" binding:"required"`
	City         string   `json:"city" binding:"required"`
	PricePerHour float64  `json:"price_per_hour" binding:"required,gte=0"`
	Photos       []string `json:"photos"`
	Amenities    []string `json:"amenities"`
	IsActive     *bool    `json:"is_active" binding:"required"`
}

type ListVenuesFilter struct {
	City        string
	MinCapacity int
	MaxPrice    float64
}

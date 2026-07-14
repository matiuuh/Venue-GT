package service

import (
	"context"
	"errors"
	"net/http"

	"github.com/google/uuid"

	"venues-service/internal/models"
	"venues-service/internal/repository"
)

type VenueService struct {
	repo *repository.VenueRepository
}

func NewVenueService(repo *repository.VenueRepository) *VenueService {
	return &VenueService{repo: repo}
}

func photosOrEmpty(photos []string) []string {
	if photos == nil {
		return []string{}
	}
	return photos
}

func (s *VenueService) Create(ctx context.Context, req models.CreateVenueRequest, ownerID uuid.UUID) (*models.Venue, error) {
	venue := &models.Venue{
		ID:           uuid.New(),
		Name:         req.Name,
		Description:  req.Description,
		Capacity:     req.Capacity,
		Address:      req.Address,
		City:         req.City,
		PricePerHour: req.PricePerHour,
		Photos:       photosOrEmpty(req.Photos),
		Amenities:    photosOrEmpty(req.Amenities),
		IsActive:     true,
		OwnerID:      ownerID,
	}

	if err := s.repo.Create(ctx, venue); err != nil {
		return nil, err
	}
	return venue, nil
}

func (s *VenueService) GetByID(ctx context.Context, id uuid.UUID) (*models.Venue, error) {
	venue, err := s.repo.GetByID(ctx, id)
	if err != nil {
		if errors.Is(err, repository.ErrNotFound) {
			return nil, models.NewAppError("Salón no encontrado", http.StatusNotFound)
		}
		return nil, err
	}
	return venue, nil
}

func (s *VenueService) List(ctx context.Context, filter models.ListVenuesFilter) ([]models.Venue, error) {
	return s.repo.List(ctx, filter)
}

func (s *VenueService) Update(ctx context.Context, id uuid.UUID, req models.UpdateVenueRequest) (*models.Venue, error) {
	existing, err := s.repo.GetByID(ctx, id)
	if err != nil {
		if errors.Is(err, repository.ErrNotFound) {
			return nil, models.NewAppError("Salón no encontrado", http.StatusNotFound)
		}
		return nil, err
	}

	existing.Name = req.Name
	existing.Description = req.Description
	existing.Capacity = req.Capacity
	existing.Address = req.Address
	existing.City = req.City
	existing.PricePerHour = req.PricePerHour
	existing.Photos = photosOrEmpty(req.Photos)
	existing.Amenities = photosOrEmpty(req.Amenities)
	existing.IsActive = *req.IsActive

	if err := s.repo.Update(ctx, existing); err != nil {
		if errors.Is(err, repository.ErrNotFound) {
			return nil, models.NewAppError("Salón no encontrado", http.StatusNotFound)
		}
		return nil, err
	}
	return existing, nil
}

func (s *VenueService) Delete(ctx context.Context, id uuid.UUID) error {
	if err := s.repo.Delete(ctx, id); err != nil {
		if errors.Is(err, repository.ErrNotFound) {
			return models.NewAppError("Salón no encontrado", http.StatusNotFound)
		}
		return err
	}
	return nil
}

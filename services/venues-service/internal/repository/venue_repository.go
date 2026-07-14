package repository

import (
	"context"
	"errors"
	"fmt"

	"github.com/google/uuid"
	"github.com/jackc/pgx/v5"
	"github.com/jackc/pgx/v5/pgxpool"

	"venues-service/internal/models"
)

var ErrNotFound = errors.New("salón no encontrado")

type VenueRepository struct {
	pool *pgxpool.Pool
}

func NewVenueRepository(pool *pgxpool.Pool) *VenueRepository {
	return &VenueRepository{pool: pool}
}

const venueColumns = `
	id, name, description, capacity, address, city, price_per_hour,
	photos, amenities, is_active, owner_id, created_at, updated_at
`

func scanVenue(row pgx.Row) (*models.Venue, error) {
	var v models.Venue
	err := row.Scan(
		&v.ID, &v.Name, &v.Description, &v.Capacity, &v.Address, &v.City, &v.PricePerHour,
		&v.Photos, &v.Amenities, &v.IsActive, &v.OwnerID, &v.CreatedAt, &v.UpdatedAt,
	)
	if err != nil {
		return nil, err
	}
	return &v, nil
}

func (r *VenueRepository) Create(ctx context.Context, v *models.Venue) error {
	query := `
		INSERT INTO venues (id, name, description, capacity, address, city, price_per_hour, photos, amenities, is_active, owner_id, created_at, updated_at)
		VALUES ($1, $2, $3, $4, $5, $6, $7, $8, $9, $10, $11, now(), now())
		RETURNING created_at, updated_at
	`
	return r.pool.QueryRow(ctx, query,
		v.ID, v.Name, v.Description, v.Capacity, v.Address, v.City, v.PricePerHour,
		v.Photos, v.Amenities, v.IsActive, v.OwnerID,
	).Scan(&v.CreatedAt, &v.UpdatedAt)
}

func (r *VenueRepository) GetByID(ctx context.Context, id uuid.UUID) (*models.Venue, error) {
	query := fmt.Sprintf(`SELECT %s FROM venues WHERE id = $1`, venueColumns)
	row := r.pool.QueryRow(ctx, query, id)

	v, err := scanVenue(row)
	if err != nil {
		if errors.Is(err, pgx.ErrNoRows) {
			return nil, ErrNotFound
		}
		return nil, err
	}
	return v, nil
}

func (r *VenueRepository) List(ctx context.Context, filter models.ListVenuesFilter) ([]models.Venue, error) {
	query := fmt.Sprintf(`
		SELECT %s FROM venues
		WHERE is_active = true
		  AND ($1 = '' OR city ILIKE $1)
		  AND ($2 = 0 OR capacity >= $2)
		  AND ($3 = 0 OR price_per_hour <= $3)
		ORDER BY created_at DESC
	`, venueColumns)

	rows, err := r.pool.Query(ctx, query, filter.City, filter.MinCapacity, filter.MaxPrice)
	if err != nil {
		return nil, err
	}
	defer rows.Close()

	venues := make([]models.Venue, 0)
	for rows.Next() {
		v, err := scanVenue(rows)
		if err != nil {
			return nil, err
		}
		venues = append(venues, *v)
	}
	return venues, rows.Err()
}

func (r *VenueRepository) Update(ctx context.Context, v *models.Venue) error {
	query := `
		UPDATE venues SET
			name = $1, description = $2, capacity = $3, address = $4, city = $5,
			price_per_hour = $6, photos = $7, amenities = $8, is_active = $9, updated_at = now()
		WHERE id = $10
		RETURNING updated_at
	`
	err := r.pool.QueryRow(ctx, query,
		v.Name, v.Description, v.Capacity, v.Address, v.City,
		v.PricePerHour, v.Photos, v.Amenities, v.IsActive, v.ID,
	).Scan(&v.UpdatedAt)

	if errors.Is(err, pgx.ErrNoRows) {
		return ErrNotFound
	}
	return err
}

func (r *VenueRepository) Delete(ctx context.Context, id uuid.UUID) error {
	tag, err := r.pool.Exec(ctx, `DELETE FROM venues WHERE id = $1`, id)
	if err != nil {
		return err
	}
	if tag.RowsAffected() == 0 {
		return ErrNotFound
	}
	return nil
}

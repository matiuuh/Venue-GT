package main

import (
	"context"
	"log"

	"venues-service/internal/config"
	"venues-service/internal/db"
	"venues-service/internal/handlers"
	"venues-service/internal/repository"
	"venues-service/internal/router"
	"venues-service/internal/service"
)

func main() {
	cfg, err := config.Load()
	if err != nil {
		log.Fatalf("error de configuración: %v", err)
	}

	if err := db.RunMigrations(cfg.DatabaseURL); err != nil {
		log.Fatalf("error aplicando migraciones: %v", err)
	}

	pool, err := db.NewPool(context.Background(), cfg.DatabaseURL)
	if err != nil {
		log.Fatalf("error conectando a la base de datos: %v", err)
	}
	defer pool.Close()

	venueRepo := repository.NewVenueRepository(pool)
	venueService := service.NewVenueService(venueRepo)
	venueHandler := handlers.NewVenueHandler(venueService)

	r := router.New(venueHandler, cfg.JWTSecret)

	log.Printf("[venues-service] escuchando en http://localhost:%s", cfg.Port)
	if err := r.Run(":" + cfg.Port); err != nil {
		log.Fatalf("error iniciando el servidor: %v", err)
	}
}

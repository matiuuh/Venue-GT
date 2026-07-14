package router

import (
	"github.com/gin-gonic/gin"

	"venues-service/internal/handlers"
	"venues-service/internal/middleware"
)

func New(venueHandler *handlers.VenueHandler, jwtSecret string) *gin.Engine {
	r := gin.Default()

	r.GET("/health", handlers.Health)

	api := r.Group("/api/venues")
	{
		api.GET("", venueHandler.List)
		api.GET("/:id", venueHandler.GetByID)

		authenticated := api.Group("")
		authenticated.Use(middleware.AuthRequired(jwtSecret), middleware.RequireRole("ADMIN"))
		{
			authenticated.POST("", venueHandler.Create)
			authenticated.PUT("/:id", venueHandler.Update)
			authenticated.DELETE("/:id", venueHandler.Delete)
		}
	}

	return r
}

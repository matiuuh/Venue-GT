package handlers

import (
	"errors"
	"net/http"
	"strconv"

	"github.com/gin-gonic/gin"
	"github.com/google/uuid"

	"venues-service/internal/middleware"
	"venues-service/internal/models"
	"venues-service/internal/service"
)

type VenueHandler struct {
	service *service.VenueService
}

func NewVenueHandler(s *service.VenueService) *VenueHandler {
	return &VenueHandler{service: s}
}

func respondError(c *gin.Context, err error) {
	var appErr *models.AppError
	if errors.As(err, &appErr) {
		c.JSON(appErr.StatusCode, gin.H{"error": appErr.Message})
		return
	}
	c.JSON(http.StatusInternalServerError, gin.H{"error": "Error interno del servidor"})
}

func parseVenueID(c *gin.Context) (uuid.UUID, error) {
	return uuid.Parse(c.Param("id"))
}

func (h *VenueHandler) Create(c *gin.Context) {
	var req models.CreateVenueRequest
	if err := c.ShouldBindJSON(&req); err != nil {
		c.JSON(http.StatusBadRequest, gin.H{"error": err.Error()})
		return
	}

	userIDStr, _ := c.Get(middleware.ContextUserID)
	ownerID, err := uuid.Parse(userIDStr.(string))
	if err != nil {
		c.JSON(http.StatusUnauthorized, gin.H{"error": "Token inválido"})
		return
	}

	venue, err := h.service.Create(c.Request.Context(), req, ownerID)
	if err != nil {
		respondError(c, err)
		return
	}
	c.JSON(http.StatusCreated, venue)
}

func (h *VenueHandler) GetByID(c *gin.Context) {
	id, err := parseVenueID(c)
	if err != nil {
		c.JSON(http.StatusBadRequest, gin.H{"error": "Id de salón inválido"})
		return
	}

	venue, err := h.service.GetByID(c.Request.Context(), id)
	if err != nil {
		respondError(c, err)
		return
	}
	c.JSON(http.StatusOK, venue)
}

func (h *VenueHandler) List(c *gin.Context) {
	filter := models.ListVenuesFilter{
		City: c.Query("city"),
	}

	if v := c.Query("min_capacity"); v != "" {
		if parsed, err := strconv.Atoi(v); err == nil {
			filter.MinCapacity = parsed
		}
	}

	if v := c.Query("max_price"); v != "" {
		if parsed, err := strconv.ParseFloat(v, 64); err == nil {
			filter.MaxPrice = parsed
		}
	}

	venues, err := h.service.List(c.Request.Context(), filter)
	if err != nil {
		respondError(c, err)
		return
	}
	c.JSON(http.StatusOK, gin.H{"venues": venues})
}

func (h *VenueHandler) Update(c *gin.Context) {
	id, err := parseVenueID(c)
	if err != nil {
		c.JSON(http.StatusBadRequest, gin.H{"error": "Id de salón inválido"})
		return
	}

	var req models.UpdateVenueRequest
	if err := c.ShouldBindJSON(&req); err != nil {
		c.JSON(http.StatusBadRequest, gin.H{"error": err.Error()})
		return
	}

	venue, err := h.service.Update(c.Request.Context(), id, req)
	if err != nil {
		respondError(c, err)
		return
	}
	c.JSON(http.StatusOK, venue)
}

func (h *VenueHandler) Delete(c *gin.Context) {
	id, err := parseVenueID(c)
	if err != nil {
		c.JSON(http.StatusBadRequest, gin.H{"error": "Id de salón inválido"})
		return
	}

	if err := h.service.Delete(c.Request.Context(), id); err != nil {
		respondError(c, err)
		return
	}
	c.Status(http.StatusNoContent)
}

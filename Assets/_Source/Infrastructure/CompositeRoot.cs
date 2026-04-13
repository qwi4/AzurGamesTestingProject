using System.Collections.Generic;
using UnityEngine;
using Game.Domain.Economy;
using Game.Domain.Grid;
using Game.Domain.Units;
using Game.Domain.Services;
using Game.Domain.Tutorial;
using Game.Domain.GameFlow;
using Game.Application.Combat;
using Game.Application.Economy;
using Game.Application.Merge;
using Game.Application.Tutorial;
using Game.Application.GameFlow;
using Game.Presentation.Enemies;
using Game.Presentation.Grid;
using Game.Presentation.Units;
using Game.Presentation.UI;
using Game.Presentation.Controllers;
using Game.Presentation.VFX;
using Game.Infrastructure.Configs;

namespace Game.Infrastructure
{
    public class CompositeRoot : MonoBehaviour
    {
        [Header("Config")]
        [SerializeField] private GameConfig _gameConfig;
        [SerializeField] private float _gameOverDelay = 1f;

        [Header("Controllers")]
        [SerializeField] private EnemyWaveController _enemyWaveController;
        [SerializeField] private UnitDragController _unitDragController;
        [SerializeField] private TutorialPresenter _tutorialPresenter;

        [Header("Scene")]
        [SerializeField] private GridView _gridView;
        [SerializeField] private WaypointPath _waypointPath;
        [SerializeField] private Transform _enemyContainer;

        [Header("UI")]
        [SerializeField] private WalletView _walletView;
        [SerializeField] private CoinFlyController _coinFlyController;
        [SerializeField] private ShopButtonView _shopButtonView;
        [SerializeField] private GameOverView _gameOverView;

        [Header("VFX")]
        [SerializeField] private MergeEffect _mergeEffectPrefab;

        private GameGrid _grid;
        private Wallet _wallet;
        private Shop _shop;
        private UnitRegistry _unitRegistry;
        private EnemyWaveService _waveService;
        private MergeService _mergeService;
        private TutorialState _tutorialState;
        private GameState _gameState;
        private EnemyFactory _enemyFactory;
        private UnitFactory _unitFactory;
        private MergeController _mergeController;
        private UnitMoveController _unitMoveController;
        private UnitDeathController _unitDeathController;
        private AttackUseCase _attackUseCase;
        private BuyUnitUseCase _buyUnitUseCase;
        private CollectRewardUseCase _collectRewardUseCase;
        private MergeUnitsUseCase _mergeUseCase;
        private UnitStatsResolver _statsResolver;
        private EnemyDeathMediator _deathMediator;
        private TutorialFlowUseCase _tutorialFlow;
        private GameOverUseCase _gameOverUseCase;
        private CtaUseCase _ctaUseCase;

        private void Awake()
        {
            BuildDomain();
            SpawnEnemies();
            BuildApplication();
            BuildPresentation();
            SpawnStarterUnit();
        }

        private void BuildDomain()
        {
            _grid = new GameGrid(_gameConfig.GridWidth, _gameConfig.GridHeight);
            _wallet = new Wallet(0);
            _shop = new Shop(_gameConfig.ShopConfig.InitialPrice, _gameConfig.ShopConfig.PriceIncrement);
            _unitRegistry = new UnitRegistry();
            _waveService = new EnemyWaveService();
            _mergeService = new MergeService();
            _tutorialState = new TutorialState();
            _gameState = new GameState();
        }

        private void SpawnEnemies()
        {
            var waypoints = _waypointPath.GetPositions();
            var spawnService = new EnemySpawnService(waypoints, _waypointPath.AttackZoneIndex);
            _enemyFactory = new EnemyFactory(_enemyContainer, spawnService);
            _enemyFactory.SpawnWave(_gameConfig.WaveConfig);
        }

        private void BuildApplication()
        {
            var damageTracker = new DamageTracker();
            var combatService = new CombatService(damageTracker);
            _attackUseCase = new AttackUseCase(combatService);
            _attackUseCase = new AttackUseCase(combatService);
            
            _collectRewardUseCase = new CollectRewardUseCase(_wallet);
            _buyUnitUseCase = new BuyUnitUseCase(_wallet, _shop, _grid, _unitRegistry);
            _mergeUseCase = new MergeUnitsUseCase(_mergeService, _grid, _unitRegistry);

            var tierStats = BuildTierStats();
            _statsResolver = new UnitStatsResolver(tierStats);

            var victoryService = new VictoryCheckService();
            _gameOverUseCase = new GameOverUseCase(_gameState, victoryService, _enemyFactory.Enemies);

            _deathMediator = new EnemyDeathMediator(_collectRewardUseCase, _gameOverUseCase);
            _deathMediator.SubscribeTo(_enemyFactory.Enemies);

            _waveService.EnemyReachedBase += _gameOverUseCase.OnEnemyReachedBase;
            _gameState.GameFinished += OnGameFinished;

            _tutorialFlow = new TutorialFlowUseCase(
                _tutorialState,
                _wallet,
                _waveService,
                _gameConfig.TutorialConfig.CoinsThreshold,
                _gameConfig.TutorialConfig.KillsRequired
            );

            _deathMediator.EnemyKilled += _tutorialFlow.OnEnemyKilled;

            _ctaUseCase = new CtaUseCase(_gameState);
            _ctaUseCase.CtaTriggered += OnCtaTriggered;
        }

        private UnitStats[] BuildTierStats()
        {
            var tiers = _gameConfig.UnitTiers;
            var result = new UnitStats[tiers.Length];

            for (int i = 0; i < tiers.Length; i++)
                result[i] = new UnitStats(tiers[i].Level, tiers[i].Damage, tiers[i].AttackCooldown);

            return result;
        }

        private Dictionary<int, ArcherController> BuildPrefabMap()
        {
            var map = new Dictionary<int, ArcherController>();
            var tiers = _gameConfig.UnitTiers;

            for (int i = 0; i < tiers.Length; i++)
                map[tiers[i].Level] = tiers[i].Prefab;

            return map;
        }

        private void BuildPresentation()
        {
            var prefabMap = BuildPrefabMap();

            _unitFactory = new UnitFactory(
                _gridView,
                _attackUseCase,
                _enemyFactory.Enemies,
                prefabMap
            );

            _unitDeathController = new UnitDeathController(_unitRegistry, _unitFactory);

            _unitMoveController = new UnitMoveController(_grid, _unitRegistry, _unitFactory, _gridView);

            _mergeController = new MergeController(_mergeUseCase, _statsResolver, _unitFactory, _unitRegistry, _gridView,
                _mergeEffectPrefab
            );

            _gridView.Build(_grid);
            _enemyWaveController.Init(_waveService, _enemyFactory.Enemies, _enemyFactory.Views);
            _unitDragController.Init(OnUnitDropped, _gridView);
            _tutorialPresenter.Init(_tutorialState, _tutorialFlow, _unitFactory);

            _walletView.Bind(_wallet);
            _coinFlyController.Bind(_collectRewardUseCase, _enemyFactory.Enemies, _enemyFactory.Views);
            _shopButtonView.Bind(_shop, _wallet, OnBuyClicked);
        }

        private void SpawnStarterUnit()
        {
            var cfg = _gameConfig.StarterUnit;
            var stats = new UnitStats(cfg.Level, cfg.Damage, cfg.AttackCooldown);
            var cell = _grid.GetCell(2, 2);

            var placed = _unitRegistry.Register(stats, cell.X, cell.Y);
            _grid.TryPlace(cell.X, cell.Y, placed.Id);

            var controller = _unitFactory.Spawn(placed);
            controller.BindPlacedUnit(placed);
        }

        private void OnBuyClicked()
        {
            if (_gameState.IsFinished) return;

            var cfg = _gameConfig.ShopConfig.PurchasableUnit;
            var stats = new UnitStats(cfg.Level, cfg.Damage, cfg.AttackCooldown);
            var placed = _buyUnitUseCase.Execute(stats);

            if (placed == null) return;

            var controller = _unitFactory.Spawn(placed);
            controller.BindPlacedUnit(placed);

            _tutorialFlow.OnUnitPurchased();
        }

        private bool OnUnitDropped(CellView from, CellView to)
        {
            if (_gameState.IsFinished) return false;

            var unitFrom = _unitRegistry.GetAt(from.X, from.Y);
            if (unitFrom == null) return false;

            var unitTo = _unitRegistry.GetAt(to.X, to.Y);

            if (unitTo != null)
            {
                if (_tutorialState.IsActive && _tutorialState.CurrentStep != TutorialStepType.MergeUnits)
                    return false;

                if (_mergeController.TryMerge(from.X, from.Y, to.X, to.Y))
                {
                    _tutorialFlow.OnMergePerformed();
                    return true;
                }

                return false;
            }

            if (_unitMoveController.TryMove(from.X, from.Y, to.X, to.Y))
                return true;

            return false;
        }

        private void OnGameFinished(GameResult result)
        {
            _waveService.Stop();
            _unitFactory.SetAllPaused(true);

            if (result == GameResult.Defeat)
                _unitDeathController.KillAll();

            if (result == GameResult.Victory)
                _unitFactory.PlayAllVictory();

            _shopButtonView.gameObject.SetActive(false);
            StartCoroutine(ShowGameOverDelayed(result));
        }

        private System.Collections.IEnumerator ShowGameOverDelayed(GameResult result)
        {
            yield return new WaitForSeconds(_gameOverDelay);
            _gameOverView.Show(result, () => _ctaUseCase.OnScreenClicked());
        }

        private void OnCtaTriggered()
        {
            Debug.Log("[CTA] Install button clicked — redirect to store");
        }

        private void OnDestroy()
        {
            _tutorialFlow?.Dispose();
            _deathMediator?.UnsubscribeAll();

            if (_ctaUseCase != null)
                _ctaUseCase.CtaTriggered -= OnCtaTriggered;

            if (_gameState != null)
                _gameState.GameFinished -= OnGameFinished;

            if (_waveService != null && _gameOverUseCase != null)
                _waveService.EnemyReachedBase -= _gameOverUseCase.OnEnemyReachedBase;

            if (_deathMediator != null)
                _deathMediator.EnemyKilled -= _tutorialFlow.OnEnemyKilled;
        }
    }
}